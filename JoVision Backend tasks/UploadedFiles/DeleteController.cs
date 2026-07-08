using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace JoVision_Backend_tasks.UploadedFiles
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeleteController : ControllerBase
    {
        private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");

        [HttpGet]
        public IActionResult Get([FromQuery] string? fileName, [FromQuery] string? fileOwner)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(fileOwner))
                {
                    return BadRequest("FileName and FileOwner are required.");
                }

                string filePath = Path.Combine(_uploadPath, fileName);
                string metadataPath = Path.Combine(_uploadPath, Path.GetFileNameWithoutExtension(fileName) + ".json");

                if (!System.IO.File.Exists(filePath) || !System.IO.File.Exists(metadataPath))
                {
                    return BadRequest("File does not exist.");
                }

                string jsonContent = System.IO.File.ReadAllText(metadataPath);
                var metadata = JsonSerializer.Deserialize<JsonElement>(jsonContent);
                string owner = metadata.GetProperty("Owner").GetString() ?? "";

                if (owner != fileOwner)
                {
                    return StatusCode(403, "Forbidden: You are not the owner of this file.");
                }
                System.IO.File.Delete(filePath);
                System.IO.File.Delete(metadataPath);

                return StatusCode(200, "File deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}