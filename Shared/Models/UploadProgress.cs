namespace Shared.Models
{
    public class UploadProgress
    {
        public int Uploaded { get; set; }
        public int Total { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;

    }
}
