using Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Core.Services
{
    public class UploadDataService : IUploadDataService
    {
        private readonly ProgressStore progressStore;
        public UploadDataService(ProgressStore progressStore)
        {
            this.progressStore = progressStore;
        }

        public async Task<bool> UploadFileAsync(List<IFormFile> files, string uploadId)
        {
            int total = files.Count;
            int uploaded = 0;

            foreach(var file in files)
            {
                // simulating delay of 2 sec
                await Task.Delay(2000);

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
