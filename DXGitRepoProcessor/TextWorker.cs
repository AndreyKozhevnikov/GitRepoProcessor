using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TestGit {
    public class TextWorker {

        public string CorrectText(string input, out bool corrected, out bool efrefsfound) {
            var efRefs = GetEFRefs(input);
            if(efRefs.Count > 0) {
                efrefsfound = true;
            } else {
                efrefsfound = false;
            }
            corrected = false;
            foreach(var efRef in efRefs) {
                var efValue = efRef.Value;
                var oldVers = efRef.Groups["version"].Value;
                var newVers = "8.*";

                if(oldVers == newVers) {
                    corrected = false;
                    return input;
                } else {
                    corrected = true;
                }
                var newEfValue = efRef.Value.Replace(oldVers, "8.*");
                input = input.Replace(efValue, newEfValue);
            }

            return input;
        }
        public List<Match> GetEFRefs(string orig) {
            var regex = new Regex("<PackageReference Include=\"Microsoft.EntityFrameworkCore.+Version=\"(?<version>.+)\" />");
            var result = regex.Matches(orig).ToList();
            return result;
        }
    }


}
