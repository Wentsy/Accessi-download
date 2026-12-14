using System;

namespace AccessiDownload
{
    internal static class VerificationMediaPolicy
    {
        public static bool Matches(string expectedId, string actualId, string mediaUrl)
        {
            Uri uri;
            return !string.IsNullOrWhiteSpace(expectedId)
                && string.Equals(expectedId, actualId, StringComparison.Ordinal)
                && Uri.TryCreate(mediaUrl, UriKind.Absolute, out uri)
                && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
        }
    }
}
