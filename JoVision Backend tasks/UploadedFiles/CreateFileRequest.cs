using Microsoft.AspNetCore.Mvc;
namespace JoVision_Backend_tasks.UploadedFiles
{
    public class CreateFileRequest
    {
        public IFormFile Image { get; set; }
        public string Owner { get; set; }
    }
}