using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AccessiDownload
{
    internal static class ShareLinkParser
    {
        public static List<string> Parse(string text)
        {
            var urls = new List<string>();
            foreach (string line in (text ?? "").Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var matches = Regex.Matches(line, @"https?://[^\s<>""“”]+", RegexOptions.IgnoreCase);
                if (matches.Count == 0) urls.Add(line.Trim()); // Preserve invalid input for the existing UI validation.
                foreach (Match match in matches)
                    urls.Add(match.Value.TrimEnd('。', '，', '！', '；', '）', '】', '》'));
            }
            // Query strings and path identifiers may be case sensitive (signed share URLs).
            return urls.Where(value => value.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        }
    }
}
