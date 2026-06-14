using BusinessLogic.Interfaces;
using Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace BusinessLogic
{
    public class UploadDataProvider(IUploadDataService uploadDataService) : IUploadDataProvider
    {        
        private readonly IUploadDataService uploadDataService = uploadDataService;
       

        public async Task<bool> UploadFileAsync(List<IFormFile> files, string uploadId)
        {
            return await this.uploadDataService.UploadFileAsync(files, uploadId);
        }
    }
}
