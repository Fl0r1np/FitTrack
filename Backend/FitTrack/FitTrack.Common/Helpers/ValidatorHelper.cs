using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Common.Helpers
{
    static class ValidatorHelper
    {

        public static bool BeAValidImageUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            // Validate that it is a properly formed URL with HTTP or HTTPS scheme
            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult) ||
                (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
            {
                return false;
            }

            // Extract the extension from the absolute path (ignoring query strings)
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg", ".bmp" };
            var extension = Path.GetExtension(uriResult.AbsolutePath).ToLowerInvariant();

            return allowedExtensions.Contains(extension);
        }

    }
}
