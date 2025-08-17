using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SmallHax.GutenbergHelper.Logic
{
    public class FileUtils
    {
        private Regex sanitizeNameRegex = new Regex(@"\<|\>|:|""|\/|\\|\||\?|\*|[\x00-\x1F]", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private Regex doubleSpaceRegex = new Regex(@"\s{2,}", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public string SanitizeFileName(string fileName)
        {
            var sanitizedFileName = sanitizeNameRegex.Replace(fileName, " ");
            sanitizedFileName = doubleSpaceRegex.Replace(sanitizedFileName, " ");
            return sanitizedFileName;
        }
    }
}
