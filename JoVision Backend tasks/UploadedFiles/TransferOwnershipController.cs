using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace JoVision_Backend_tasks.UploadedFiles
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransferOwnershipController : ControllerBase
    {
        private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");

        [HttpGet]
        public IActionResult Get([FromQuery] string? oldOwner, [FromQuery] string? newOwner)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(oldOwner) || string.IsNullOrWhiteSpace(newOwner))
                {
                    return BadRequest("OldOwner and NewOwner are required.");
                }

                var jsonFiles = Directory.GetFiles(_uploadPath, "*.json");

                foreach (var jsonFile in jsonFiles)
                {
                    string jsonContent = System.IO.File.ReadAllText(jsonFile);
                    var data = JsonSerializer.Deserialize<JsonElement>(jsonContent);
                    string owner = data.GetProperty("Owner").GetString() ?? "";

                    if (owner == oldOwner)
                    {
                        DateTime creationTime = data.GetProperty("CreationTime").GetDateTime();
                        DateTime lastModificationTime = data.GetProperty("LastModificationTime").GetDateTime();

                        var updatedMetadata = new
                        {
                            Owner = newOwner,
                            CreationTime = creationTime,
                            LastModificationTime = lastModificationTime
                        };

                        string updatedJson = JsonSerializer.Serialize(updatedMetadata, new JsonSerializerOptions { WriteIndented = true });
                        System.IO.File.WriteAllText(jsonFile, updatedJson);
                    }
                }

                var newOwnerFiles = new List<object>();
                var allJsonFiles = Directory.GetFiles(_uploadPath, "*.json");

                foreach (var jsonFile in allJsonFiles)
                {
                    string jsonContent = System.IO.File.ReadAllText(jsonFile);
                    var data = JsonSerializer.Deserialize<JsonElement>(jsonContent);
                    string owner = data.GetProperty("Owner").GetString() ?? "";

                    if (owner == newOwner)
                    {
                        string fileName = Path.GetFileNameWithoutExtension(jsonFile) + ".jpg";
                        newOwnerFiles.Add(new { FileName = fileName, Owner = owner });
                    }
                }

                return Ok(newOwnerFiles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}