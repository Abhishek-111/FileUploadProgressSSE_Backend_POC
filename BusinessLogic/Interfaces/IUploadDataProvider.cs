using Microsoft.AspNetCore.Http;

namespace BusinessLogic.Interfaces
{
    public interface IUploadDataProvider
    {
        /// <summary>
        /// Method to upload the files
        /// </summary>
        /// <param name="files"></param>
        /// <param name="uploadId"></param>
        /// <returns></returns>
        Task<bool> UploadFileAsync(List<IFormFile> files, string uploadId);
    }
}