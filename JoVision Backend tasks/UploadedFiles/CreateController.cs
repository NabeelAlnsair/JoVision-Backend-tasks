using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace JoVision_Backend_tasks.UploadedFiles
{
    [ApiController]
    [Route("api/[controller]")]
    public class CreateController : ControllerBase
    {
        private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");

        [HttpPost]
        public IActionResult Post([FromForm] CreateFileRequest request)
        {
            try
            {
                if (request.Image == null || string.IsNullOrWhiteSpace(request.Owner))
                {
                    return BadRequest("Image and Owner are required.");
                }

                var extension = Path.GetExtension(request.Image.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg")
                {
                    return BadRequest("Only JPG images are allowed.");
                }

                if (!Directory.Exists(_uploadPath))
                {
                    Directory.CreateDirectory(_uploadPath);
                }

                string fileName = request.Image.FileName;
                string filePath = Path.Combine(_uploadPath, fileName);
                string metadataPath = Path.Combine(_uploadPath, Path.GetFileNameWithoutExtension(fileName) + ".json");

                if (System.IO.File.Exists(filePath))
                {
                    return BadRequest("A file with this name already exists.");
                }

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    request.Image.CopyTo(stream);
                }

                var metadata = new
                {
                    Owner = request.Owner,
                    CreationTime = DateTime.UtcNow,
                    LastModificationTime = DateTime.UtcNow
                };

                string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(metadataPath, json);

                return StatusCode(201, "File created successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}