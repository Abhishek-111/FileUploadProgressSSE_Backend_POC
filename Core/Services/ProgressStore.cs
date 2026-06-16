using Shared.Models;
using System.Collections.Concurrent;

namespace Core.Services
{   
    public class ProgressStore
    {
        /// <summary>
        /// ConcurrentDictionary
        /// </summary>
        private readonly ConcurrentDictionary<string, UploadProgress> progress = new ConcurrentDictionary<string, UploadProgress>();

        /// <summary>
        /// method to update the upload progress
        /// </summary>
        /// <param name="uploadId"></param>
        /// <param name="progress"></param>
        /// <returns></returns>
        public bool Update(string uploadId, UploadProgress progress)
        {
            //bool result = this.progress.TryAdd(uploadId, progress);
            this.progress[uploadId] = progress;
            return true;
        }

        /// <summary>
        /// Fetches the dictionary content based on uploadId
        /// </summary>
        /// <param name="uploadId"></param>
        /// <returns></returns>
        public UploadProgress? Get(string uploadId)
        {
            this.progress.TryGetValue(uploadId, out UploadProgress progress);
            return progress;
        }

        /// <summary>
        /// Removes items from dictionary
        /// </summary>
        /// <param name="uploadId"></param>
        public void Remove(string uploadId)
        {
            this.progress.TryRemove(uploadId, out _);
        }
    }
}
