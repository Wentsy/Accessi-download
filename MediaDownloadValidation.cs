using System;
using System.IO;
using System.Net;
using System.Text;

namespace AccessiDownload
{
    internal static class MediaDownloadValidation
    {
        public static bool CanTryAlternative(WebException error)
        {
            var response = error.Response as HttpWebResponse;
            if (response == null) return false;
            int status = (int)response.StatusCode;
            // Never amplify a rate limit or retry a login challenge automatically.
            return status == 403 || status == 404 || status == 410;
        }

        public static void ValidateResponse(string contentType)
        {
            string type = (contentType ?? "").ToLowerInvariant();
            if (type.StartsWith("text/") || type.Contains("json") || type.Contains("xml")
                || type.Contains("mpegurl"))
                throw new InvalidDataException("網站回傳驗證頁、錯誤訊息或播放清單，未取得影片；請在內建瀏覽器完成驗證後重試。");
        }

        public static void ValidatePrefix(byte[] buffer, int count)
        {
            string prefix = Encoding.UTF8.GetString(buffer, 0, Math.Min(count, 256))
                .TrimStart('\uFEFF', ' ', '\r', '\n', '\t');
            if (prefix.StartsWith("<") || prefix.StartsWith("{") || prefix.StartsWith("[")
                || prefix.StartsWith("#EXTM3U", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("下載內容不是影片，已停止儲存，請稍後重新解析網址。");
        }

        public static void ValidateLength(long received, long expected)
        {
            if (received == 0 || (expected >= 0 && received != expected))
                throw new InvalidDataException("影片下載不完整，請重新下載；未將暫存檔標示為完成。");
        }
    }
}
