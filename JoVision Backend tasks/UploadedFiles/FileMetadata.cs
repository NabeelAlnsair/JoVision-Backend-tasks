namespace JoVision_Backend_tasks.UploadedFiles
{
    public class FileMetadata
    {
        public string FileName { get; set; }
        public string Owner { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime LastModificationTime { get; set; }
    }
}