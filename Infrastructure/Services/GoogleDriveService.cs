using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Infrastructure.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Shared.Constants;

namespace Infrastructure.Services
{
    public class GoogleDriveService : IGoogleDriveService
    {
        private DriveService? driveService;

        /// <summary>
        /// Initialize the drive service
        /// </summary>
        /// <returns></returns>
        public async Task InitializeAsync()
        {
            using var stream = new FileStream(
                Constants.CREDENTIALS_PATH,
                FileMode.Open,
                FileAccess.Read);

            var credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                GoogleClientSecrets.FromStream(stream).Secrets,
                new[] { DriveService.Scope.DriveFile },
                "user",
                CancellationToken.None,
                new FileDataStore("GoogleDriveToken", true));

            driveService = new DriveService(
                new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = Constants.APPLICATION_NAME
                });
        }      

        ///<inheritdoc/>
        public async Task UploadFileAsync(IFormFile file)
        {
            try
            {                
                await InitializeAsync();

                if (driveService == null)
                {
                    throw new InvalidOperationException("Google Drive service is not initialized.");
                }             

                var metadata =
                    new Google.Apis.Drive.v3.Data.File
                    {
                        Name = file.FileName,
                        Parents = new List<string>
                        {
                            Constants.GOOGLE_DRIVE_FOLDER_ID
                        }
                    };

                using var stream = file.OpenReadStream();

                var request = driveService.Files.Create(
                    metadata,
                    stream,
                    file.ContentType);

                request.Fields = "id,name";

                var result = await request.UploadAsync();

                if (result.Status != Google.Apis.Upload.UploadStatus.Completed)
                {
                    throw result.Exception ?? new Exception("Upload failed.");
                }
            }
            catch(Exception ex)
            {
                throw;
            }
            
        }
    }
}
