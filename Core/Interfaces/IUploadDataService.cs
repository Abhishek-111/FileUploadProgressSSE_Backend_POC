using Microsoft.AspNetCore.Http;

namespace Core.Interfaces
{
    public interface IUploadDataService
    {
        /// <summary>
        /// Mehtod to upload file 
        /// </summary>
        /// <param name="files"></param>
        /// <param name="uploadId"></param>
        /// <returns></returns>
        Task<bool> UploadFileAsync(List<IFormFile> files, string uploadId);
    }
}