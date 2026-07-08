using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace JoVision_Backend_tasks.UploadedFiles
{
    [ApiController]
    [Route("api/[controller]")]
    public class UpdateController : ControllerBase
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

                string fileName = request.Image.FileName;
                string filePath = Path.Combine(_uploadPath, fileName);
                string metadataPath = Path.Combine(_uploadPath, Path.GetFileNameWithoutExtension(fileName) + ".json");

                if (!System.IO.File.Exists(filePath) || !System.IO.File.Exists(metadataPath))
                {
                    return BadRequest("File does not exist.");
                }

                string existingJson = System.IO.File.ReadAllText(metadataPath);
                var existingMetadata = JsonSerializer.Deserialize<JsonElement>(existingJson);
                string existingOwner = existingMetadata.GetProperty("Owner").GetString() ?? "";
                DateTime creationTime = existingMetadata.GetProperty("CreationTime").GetDateTime();

                if (existingOwner != request.Owner)
                {
                    return StatusCode(403, "Forbidden: You are not the owner of this file.");
                }

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    request.Image.CopyTo(stream);
                }

                var updatedMetadata = new
                {
                    Owner = request.Owner,
                    CreationTime = creationTime,
                    LastModificationTime = DateTime.UtcNow
                };

                string json = JsonSerializer.Serialize(updatedMetadata, new JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(metadataPath, json);

                return Ok("File updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}