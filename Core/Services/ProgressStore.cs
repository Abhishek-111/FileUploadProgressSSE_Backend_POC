using System.Collections.Concurrent;

namespace Core.Services
{
    public class UploadProgress
    {
        public int Uploaded { get; set; }
        public int Total { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;

    }
    public class ProgressStore
    {
        private readonly ConcurrentDictionary<string, UploadProgress> progress = new ConcurrentDictionary<string, UploadProgress>();

        public bool Update(string uploadId, UploadProgress progress)
        {
            //bool result = this.progress.TryAdd(uploadId, progress);
            this.progress[uploadId] = progress;
            return true;
        }

        public UploadProgress? Get(string uploadId)
        {
            this.progress.TryGetValue(uploadId, out UploadProgress progress);
            return progress;
        }

        public void Remove(string uploadId)
        {
            this.progress.TryRemove(uploadId, out _);
        }
    }
}
