using Microsoft.AspNetCore.Http;

namespace Shared.Utility
{
    /// <summary>
    /// FileValidationUtility class
    /// </summary>
    public class FileValidationUtility
    {
        /// <summary>
        /// Contains formats of VideoMimeTypes
        /// </summary>
        private static readonly string[] VideoMimeTypes =
        {
            "video/mp4",
            "video/mpeg",
            "video/quicktime",
            "video/x-msvideo",      // avi
            "video/x-ms-wmv",       // wmv
            "video/webm",
            "video/x-matroska"      // mkv
        };

        /// <summary>
        /// Contains formats of VideoExtensions
        /// </summary>
        private static readonly string[] VideoExtensions =
        {
            ".mp4",
            ".mpeg",
            ".mpg",
            ".mov",
            ".avi",
            ".wmv",
            ".webm",
            ".mkv"
        };

        /// <summary>
        /// Determines whether file is of type video 
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static bool IsVideoFile(IFormFile file)
        {
            if (file == null)
                return false;

            if (VideoMimeTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
                return true;

            string extension = Path.GetExtension(file.FileName);

            return VideoExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
        }
    }
}
