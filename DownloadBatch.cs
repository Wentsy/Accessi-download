using System;
using System.Collections.Generic;

namespace AccessiDownload
{
    internal sealed class DownloadBatch
    {
        public readonly List<string> Urls = new List<string>();
        public readonly int Offset;
        private readonly bool bilibili;

        private DownloadBatch(int offset, bool bilibili)
        {
            Offset = offset;
            this.bilibili = bilibili;
        }

        // yt-dlp options apply to an entire process. Keep adjacent URLs together
        // without applying Bilibili's range policy to unrelated sites.
        public static IEnumerable<DownloadBatch> Split(List<string> urls)
        {
            DownloadBatch batch = null;
            for (int i = 0; i < urls.Count; i++)
            {
                bool bili = IsBilibili(urls[i]);
                if (batch == null || batch.bilibili != bili)
                {
                    if (batch != null) yield return batch;
                    batch = new DownloadBatch(i, bili);
                }
                batch.Urls.Add(urls[i]);
            }
            if (batch != null) yield return batch;
        }

        private static bool IsBilibili(string url)
        {
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)) return false;
            string host = "." + uri.Host.TrimEnd('.');
            return host.EndsWith(".bilibili.com", StringComparison.OrdinalIgnoreCase)
                || host.EndsWith(".b23.tv", StringComparison.OrdinalIgnoreCase)
                || host.EndsWith(".bili2233.cn", StringComparison.OrdinalIgnoreCase)
                || host.EndsWith(".bilivideo.com", StringComparison.OrdinalIgnoreCase);
        }

        public void AddDownloadOptions(List<string> args)
        {
            // Some Bilibili CDNs return 567 for missing or open-ended Range.
            // Let yt-dlp calculate both bounds, including when resuming a .part.
            if (!bilibili) return;
            args.Add("--http-chunk-size");
            args.Add("10M");
        }
    }
}
