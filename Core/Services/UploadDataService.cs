using Core.Interfaces;
using Infrastructure.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Core.Services
{
    public class UploadDataService : IUploadDataService
    {
        private readonly ProgressStore progressStore;
        private readonly IGoogleDriveService googleDriveService;
        public UploadDataService(ProgressStore progressStore, IGoogleDriveService googleDriveService)
        {
            this.progressStore = progressStore;
            this.googleDriveService = googleDriveService;
        }

        public async Task<bool> UploadFileAsync(List<IFormFile> files, string uploadId)
        {
            int total = files.Count;
            int uploaded = 0;

            foreach(var file in files)
            {
                // simulating delay of 2 sec
                //await Task.Delay(2000);
                await this.googleDriveService.UploadFileAsync(file);

                uploaded += 1;

                var uploadProgress = new UploadProgress()
                {
                    Uploaded = uploaded,
                    Total = total,
                    Message = $"{file.FileName} uploaded",
                    IsCompleted = uploaded == total
                };

                bool isUpdated = this.progressStore.Update(uploadId, uploadProgress);                    
            }
            return true;
        }
    }
}
