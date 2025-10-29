using MyApp;
using Newtonsoft.Json.Linq;
using Octokit;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;


namespace TestGit {
    public class MyWorker {
        const string branchNameRest = "24.2.1%2B";
        const string branchNameNet = "24.2.1+";
        public void Process() {

            var client = CreateClient();
            var org = "DevExpress-Examples";

            var allOrgTeams = client.Organization.Team.GetAll(org).Result;
            var xafTeam = allOrgTeams.Where(x => x.Name.Contains("XAF")).FirstOrDefault();
            if(xafTeam == null) {
                return;
            }
            var teamRepos = client.Organization.Team.GetAllRepositories(xafTeam.Id).Result;

            // var teamRepos = new List<string>() { "test" };

            var textWorker = new TextWorker();
            for(int i = 0; i < teamRepos.Count; i++) {
                // var targetRepo = teamRepos.Where(x => x.Name.Contains("xaf-blazor-open-detail-view"));
                //   var targetRepo = teamRepos.Where(x => x.Name.Contains("xaf-how-to-use-data-from-security-in-criterion")).FirstOrDefault();
                // var id = testRep.Id;

                // var targetRepo2 = client.Repository.Get(id).Result;
                //   var targetRepo = client.Repository.Get(128585482).Result;
                var targetRepo = teamRepos[i];


                var targetRepoId = targetRepo.Id;
                Console.WriteLine(string.Format("repo - {0},{3}, {1}/{2}", targetRepo.Name, i, teamRepos.Count, targetRepo.Id));

                if(targetRepo.Name.Contains("deprecated") || targetRepo.Name.Contains("obsolete") || targetRepo.Name.Contains("out-of-maintenance")) {
                    continue;
                }
                if(targetRepo.Private) {
                    using(StreamWriter sw = File.AppendText(string.Format("myerrors{0}.log", DateTime.Now.ToString("ddMM")))) {
                        sw.WriteLine(string.Format("{0} - {1} - {2}", targetRepo.Id, targetRepo.Name, "private"));
                    }
                    continue;
                }

                CheckForApiRateLimit(client, i);

                // Clone repository to c:\Repos\XAFExamples\ folder
                CloneRepository(targetRepo);

                //var br = client.Repository.Branch.GetAll(targetRepoId).Result;


                //var br242 = br.Where(x => x.Name == branchNameNet).FirstOrDefault();
                //if(br242 == null) {
                //    continue;
                //}
                //var csProjs = GetAllCSProjsFromEF(client, targetRepoId, branchNameRest);

                //foreach(var csFile in csProjs) {
                //    var file = client.Repository.Content.GetAllContentsByRef(targetRepoId, csFile, branchNameRest).Result[0];
                //    var wrongRef = "<PackageReference Include=\"Microsoft.EntityFrameworkCore";

                //    var isNeedToUpdate = file.Content.Contains(wrongRef);
                //    if(!isNeedToUpdate) {
                //        continue;
                //    }

                //    var newContent = textWorker.CorrectText(file.Content, out bool isCorrected, out bool efreffound);
                //    if(!efreffound) {
                //        using(StreamWriter sw = File.AppendText(string.Format("myerrors{0}.log", DateTime.Now.ToString("ddMM")))) {
                //            sw.WriteLine(string.Format("{0} - {1} - {2}", targetRepo.Id, targetRepo.Name, "efrefsnotfound"));
                //        }
                //        continue;
                //    }
                //    if(!isCorrected) {
                //        continue;
                //    }
                //    var updateRequest = new UpdateFileRequest("API update EF references to 8", newContent, file.Sha, branchNameNet);
                //    using(StreamWriter sw = File.AppendText(string.Format("mylog{0}.log", DateTime.Now.ToString("ddMM")))) {
                //        sw.WriteLine(string.Format("{0} - {1} - {2}", targetRepo.Id, targetRepo.Name, csFile));
                //    }
                //    var updatefile = client.Repository.Content.UpdateFile(targetRepoId, csFile, updateRequest).Result;

                //}
            }
        }

        public static void CheckForApiRateLimit(GitHubClient client, int index) {
            Thread.Sleep(300);
            if(index % 50 == 0) {
                var apiInfo = client.GetLastApiInfo();
                Console.WriteLine("Remaining :" + apiInfo.RateLimit.Remaining);
                Console.WriteLine("Reset: " + apiInfo.RateLimit.Reset);
                if(apiInfo.RateLimit.Remaining <= 200) {
                    var now = DateTime.UtcNow;
                    var timeToSleep = apiInfo.RateLimit.Reset - now;
                    timeToSleep.Add(new TimeSpan(0, 5, 0));
                    Thread.Sleep(timeToSleep);
                }
            }
        }

        public void CloneRepository(Repository targetRepo) {
            try {
                var baseClonePath = @"c:\Repos\XAFExamples\";
                var repoPath = Path.Combine(baseClonePath, targetRepo.Name);
                
                // Create base directory if it doesn't exist
                if (!Directory.Exists(baseClonePath)) {
                    Directory.CreateDirectory(baseClonePath);
                }
                
                // Skip if repository already exists
                if (Directory.Exists(repoPath)) {
                    Console.WriteLine($"Repository {targetRepo.Name} already exists, skipping clone");
                    return;
                }
                
                Console.WriteLine($"Cloning repository: {targetRepo.Name}");
                
                var processStartInfo = new ProcessStartInfo {
                    FileName = "git",
                    Arguments = $"clone {targetRepo.CloneUrl} \"{repoPath}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                
                using (var process = System.Diagnostics.Process.Start(processStartInfo)) {
                    process.WaitForExit();
                    
                    if (process.ExitCode == 0) {
                        Console.WriteLine($"Successfully cloned {targetRepo.Name}");
                        
                        // Log successful clone
                        using (StreamWriter sw = File.AppendText(string.Format("cloning_success_{0}.log", DateTime.Now.ToString("ddMM")))) {
                            sw.WriteLine(string.Format("{0} - {1} - {2}", targetRepo.Id, targetRepo.Name, "cloned successfully"));
                        }
                    } else {
                        var error = process.StandardError.ReadToEnd();
                        Console.WriteLine($"Failed to clone {targetRepo.Name}: {error}");
                        
                        // Log cloning error
                        using (StreamWriter sw = File.AppendText(string.Format("cloning_errors_{0}.log", DateTime.Now.ToString("ddMM")))) {
                            sw.WriteLine(string.Format("{0} - {1} - {2}", targetRepo.Id, targetRepo.Name, $"clone failed: {error}"));
                        }
                    }
                }
            } catch (Exception ex) {
                Console.WriteLine($"Exception while cloning {targetRepo.Name}: {ex.Message}");
                
                // Log exception
                using (StreamWriter sw = File.AppendText(string.Format("cloning_errors_{0}.log", DateTime.Now.ToString("ddMM")))) {
                    sw.WriteLine(string.Format("{0} - {1} - {2}", targetRepo.Id, targetRepo.Name, $"exception: {ex.Message}"));
                }
            }
        }

        public List<string> GetAllCSProjsFromEF(GitHubClient client, long repositoryId, string branchName) {
            var list = new List<string>();
            var csContent = client.Repository.Content.GetAllContentsByRef(repositoryId, branchName).Result;

            foreach(var itm in csContent) {
                ProcessDir(client, repositoryId, branchName, itm.Path, list);
            }
            return list;
        }

        public void ProcessDir(GitHubClient client, long repositoryId, string branchName, string path, List<string> result) {
            var folderFiles = client.Repository.Content.GetAllContentsByRef(repositoryId, path, branchNameRest).Result;

            var csProjItem = folderFiles.Where(x => x.Name.EndsWith("csproj")).FirstOrDefault();
            if(csProjItem != null) {
                var csPath = csProjItem.Path;
                result.Add(csPath); ;
            } else {
                foreach(var item in folderFiles) {
                    if(item.Type.Value == ContentType.Dir) {
                        var newPath = item.Path;
                        ProcessDir(client, repositoryId, branchName, newPath, result);
                    }
                }
            }
        }

        public GitHubClient CreateClient() {
            var dir = Path.GetDirectoryName(typeof(Program).Assembly.Location);

            //  var token = "yourtoken"; //https://github.com/settings/tokens
            var token = GetToken("github");
            var client = new GitHubClient(new ProductHeaderValue("DXExamplesHelper"));
            client.Credentials = new Credentials(token);
            return client;
        }
        static JToken secrets = null;
        public static string GetToken(string tokenName) {
            if(secrets == null) {
                var secretsTxt = File.ReadAllText("MyTokens.txt");
                secrets = JToken.Parse(secretsTxt);
            }
            var token = secrets.Value<string>(tokenName);
            return token;
        }
    }
}
