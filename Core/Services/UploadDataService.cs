using Core.Interfaces;
using Infrastructure.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Shared.Models;
using Shared.Utility;

namespace Core.Services
{
    public class UploadDataService : IUploadDataService
    {
        /// <summary>
        /// Progress Store dependency
        /// </summary>
        private readonly ProgressStore progressStore;

        /// <summary>
        /// Google drive service
        /// </summary>
        private readonly IGoogleDriveService googleDriveService;

        /// <summary>
        /// UploadDataService Constructor
        /// </summary>
        /// <param name="progressStore"></param>
        /// <param name="googleDriveService"></param>
        public UploadDataService(ProgressStore progressStore, IGoogleDriveService googleDriveService)
        {
            this.progressStore = progressStore;
            this.googleDriveService = googleDriveService;
        }

        ///<inheritdoc/>
        public async Task<bool> UploadFileAsync(List<IFormFile> files, string uploadId)
        {
            int total = files.Count;
            int uploaded = 0;

            foreach(var file in files)
            {
                if (FileValidationUtility.IsVideoFile(file))
                {
                    continue; 
                }

                //await this.googleDriveService.UploadFileAsync(file);

                uploaded += 1;

                UploadProgress uploadProgress = new UploadProgress()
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
