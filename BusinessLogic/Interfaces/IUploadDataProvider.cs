using Microsoft.AspNetCore.Http;

namespace BusinessLogic.Interfaces
{
    public interface IUploadDataProvider
    {
        Task<bool> UploadFileAsync(List<IFormFile> files, string uploadId);
    }
}