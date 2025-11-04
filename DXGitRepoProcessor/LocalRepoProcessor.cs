using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;

namespace DXGitRepoProcessor {
    public class LocalRepoProcessor {

       public void Process() {
            var repoPath = @"c:\Repos\XAFExamples\";

            // Check if the base repository path exists
            if (!Directory.Exists(repoPath)) {
                Console.WriteLine($"Repository path does not exist: {repoPath}");
                return;
            }

            // Get all directories in the repo path
            var directories = Directory.GetDirectories(repoPath);
            
            Console.WriteLine($"Found {directories.Length} directories in {repoPath}");
            
            // Process each directory
            foreach (var directory in directories) {
                ProcessRepo(directory);
            }
        }

        void ProcessRepo(string repoPath) {
            Console.WriteLine($"Processing local repository at: {repoPath}");
            
            // Check if this is a valid Git repository
            if (!Directory.Exists(Path.Combine(repoPath, ".git"))) {
                Console.WriteLine($"Not a Git repository: {repoPath}");
                return;
            }
            
            try {
                const string branchName = "25.2.1+";

                // Create and checkout new branch
                //Console.WriteLine($"Creating and checking out branch: {branchName}");
                //if (!ExecuteGitCommand(repoPath, $"checkout -b {branchName}")) {
                //    // Branch might already exist, try to checkout existing branch
                //    Console.WriteLine($"Branch might already exist, trying to checkout: {branchName}");
                //    if (!ExecuteGitCommand(repoPath, $"checkout {branchName}")) {
                //        Console.WriteLine($"Failed to checkout branch {branchName} in {repoPath}");
                //        return;
                //    }
                //}

                // Add all changes
                //Console.WriteLine("Adding all changes to git");
                //if (!ExecuteGitCommand(repoPath, "add .")) {
                //    Console.WriteLine($"Failed to add changes in {repoPath}");
                //    return;
                //}

                //// Check if there are any changes to commit
                //if (!HasChangesToCommit(repoPath)) {
                //    Console.WriteLine("No changes to commit");
                //} else {
                //    // Commit changes
                //    Console.WriteLine("Committing changes");
                //   // if (!ExecuteGitCommand(repoPath, "commit -m \"Update to version 25.2.1+\"")) {
                //    if (!ExecuteGitCommand(repoPath, "commit -m \"remove baks\"")) {
                //        Console.WriteLine($"Failed to commit changes in {repoPath}");
                //        return;
                //    }
                //}

                //Push the branch to remote
                Console.WriteLine($"Pushing branch {branchName} to remote");
                if(!ExecuteGitCommand(repoPath, $"push -u origin {branchName}")) {
                    Console.WriteLine($"Failed to push branch {branchName} in {repoPath}");
                    return;
                }
                Thread.Sleep(2000);  // To avoid overwhelming the remote server
                Console.WriteLine($"Successfully processed repository: {repoPath}");
                
            } catch (Exception ex) {
                Console.WriteLine($"Exception while processing repository {repoPath}: {ex.Message}");
            }
        }
        
        private bool ExecuteGitCommand(string repoPath, string gitArguments) {
            try {
                var processStartInfo = new ProcessStartInfo {
                    FileName = "git",
                    Arguments = gitArguments,
                    WorkingDirectory = repoPath,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = false
                };
                
                using (var process = System.Diagnostics.Process.Start(processStartInfo)) {
                    process.WaitForExit();
                    
                    var output = process.StandardOutput.ReadToEnd();
                    var error = process.StandardError.ReadToEnd();
                    
                    if (process.ExitCode == 0) {
                        if (!string.IsNullOrWhiteSpace(output)) {
                            Console.WriteLine($"Git output: {output.Trim()}");
                        }
                        return true;
                    } else {
                        if (!string.IsNullOrWhiteSpace(error)) {
                            Console.WriteLine($"Git error: {error.Trim()}");
                        }
                        return false;
                    }
                }
            } catch (Exception ex) {
                Console.WriteLine($"Exception executing git command '{gitArguments}': {ex.Message}");
                return false;
            }
        }
        
        private bool HasChangesToCommit(string repoPath) {
            try {
                var processStartInfo = new ProcessStartInfo {
                    FileName = "git",
                    Arguments = "status --porcelain",
                    WorkingDirectory = repoPath,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                
                using (var process = System.Diagnostics.Process.Start(processStartInfo)) {
                    process.WaitForExit();
                    
                    if (process.ExitCode == 0) {
                        var output = process.StandardOutput.ReadToEnd();
                        return !string.IsNullOrWhiteSpace(output);
                    }
                }
            } catch (Exception ex) {
                Console.WriteLine($"Exception checking git status: {ex.Message}");
            }
            
            return false;
        }
    }
}
