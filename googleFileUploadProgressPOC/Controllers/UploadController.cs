using BusinessLogic.Interfaces;
using Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace googleFileUploadProgressPOC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController(IUploadDataProvider uploadDataProvider) : ControllerBase
    {
        /// <summary>
        /// IUploadDataProvider
        /// </summary>
        private readonly IUploadDataProvider uploadDataProvider = uploadDataProvider;

        /// <summary>
        /// UploadFiles Action method
        /// </summary>
        /// <param name="files"></param>
        /// <param name="uploadId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UploadFiles([FromForm] List<IFormFile> files, [FromForm] string uploadId)
        {
            bool isSuccess = await this.uploadDataProvider.UploadFileAsync(files, uploadId);

            return Ok(isSuccess);
        }

        /// <summary>
        /// Progress SSE
        /// </summary>
        /// <param name="uploadId"></param>
        /// <param name="progressStore"></param>
        /// <returns></returns>
        [HttpGet("progress/{uploadId}")]
        public async Task Progress(string uploadId, [FromServices] ProgressStore progressStore)
        {
            Response.Headers.Append("Content-Type", "text/event-stream");

            while (!HttpContext.RequestAborted.IsCancellationRequested)
            {
                var progress = progressStore.Get(uploadId);

                if(progress != null)
                {
                    var json = System.Text.Json.JsonSerializer.Serialize(progress);

                    await Response.WriteAsync($"data: {json}\n\n");
                    await Response.Body.FlushAsync();

                    if (progress.Uploaded == progress.Total)
                    {
                        break;
                    }
                }
                await Task.Delay(500);
            }
        }
    }
}
