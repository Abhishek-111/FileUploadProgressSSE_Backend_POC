using Microsoft.AspNetCore.Http;

namespace Infrastructure.Services.Interfaces
{
    public interface IGoogleDriveService
    {
        /// <summary>
        /// Uploads file to google drive
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        Task UploadFileAsync(IFormFile file);
    }
}