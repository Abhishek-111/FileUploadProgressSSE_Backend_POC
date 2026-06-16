using Microsoft.AspNetCore.Http;

namespace Infrastructure.Services.Interfaces
{
    public interface IGoogleDriveService
    {
        Task UploadFileAsync(IFormFile file);
    }
}