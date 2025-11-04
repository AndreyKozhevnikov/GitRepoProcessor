using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DXGitRepoProcessor {
    internal class NetRemover {


        public void MainMethod() {
            const string baseDir = @"c:\Repos\XAFExamples\";
            foreach(var file in Directory.EnumerateFiles(baseDir, "*.cs", SearchOption.AllDirectories)) {
                Console.WriteLine(file);
                var lines = File.ReadAllLines(file).ToList();
                if(Process(lines,file)) {
                    File.WriteAllLines(file, lines, Encoding.UTF8);
                }
            }
            Console.WriteLine("Finished.");
            Console.ReadKey();
        }

        static bool Process(List<string> lines,string fileName) {
            bool changed = false;
            for(int i = 0; i < lines.Count; i++) {
                if(lines[i].Trim() == "#if NET") {
                    int _endIf = FirstIndexOf(lines, i, s => s == "#endif");
                    int _else = FirstIndexOf(lines, i, s => s == "#else");
                    if(_endIf != -1) {
                        if(_else > _endIf)
                            _else = -1;
                        if(_else != -1) {
                            lines.RemoveRange(_else, _endIf - _else + 1);
                            lines.RemoveAt(i);
                        } else {
                            lines.RemoveAt(_endIf);
                            lines.RemoveAt(i);
                        }
                        changed = true;
                        i--;
                        continue;
                    }

                    Console.WriteLine($"matched #if NET in file {fileName} at line {i + 1}");
                }
                if(lines[i].Trim() == "#if !NET") {
                    int _endIf = FirstIndexOf(lines, i, s => s == "#endif");
                    int _else = FirstIndexOf(lines, i, s => s == "#else");
                    if(_endIf != -1) {
                        if(_else > _endIf)
                            _else = -1;
                        if(_else != -1) {
                            lines.RemoveAt(_endIf);
                            lines.RemoveAt(_else);
                            lines.RemoveRange(i, _else - i);
                        } else {
                            lines.RemoveRange(i, _endIf - i + 1);
                        }
                        changed = true;
                        i--;
                        continue;
                    }
                    Console.WriteLine($"matched #if !NET in file {fileName} at line {i + 1}");
                }
            }
            return changed;
        }

        static int FirstIndexOf(List<string> lines, int startFrom, Func<string, bool> predicate) {
            for(int i = startFrom; i < lines.Count; i++) {
                if(predicate(lines[i].Trim()))
                    return i;
            }
            return -1;
        }
    }

}
