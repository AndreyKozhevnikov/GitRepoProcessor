using System;

using System.Net;
using Octokit;
using Newtonsoft.Json.Linq;
using TestGit;

namespace MyApp;
internal class Program {
    static void Main(string[] args) {
        Console.WriteLine("Hello World!");
        var wrk = new MyWorker();
        wrk.Process();
    }


  



   
}
