using Microsoft.AspNetCore.Http;

namespace Core.Interfaces
{
    public interface IUploadDataService
    {
        Task<bool> UploadFileAsync(List<IFormFile> files, string uploadId);
    }
}