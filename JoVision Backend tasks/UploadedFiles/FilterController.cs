using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace JoVision_Backend_tasks.UploadedFiles
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilterController : ControllerBase
    {
        private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");

        [HttpPost]
        public IActionResult Post([FromForm] FilterRequest request)
        {
            try
            {
                if (!Enum.IsDefined(typeof(FilterType), request.FilterType))
                {
                    return BadRequest("Invalid FilterType.");
                }

                var allMetadata = new List<FileMetadata>();
                var jsonFiles = Directory.GetFiles(_uploadPath, "*.json");

                foreach (var jsonFile in jsonFiles)
                {
                    string jsonContent = System.IO.File.ReadAllText(jsonFile);
                    var data = JsonSerializer.Deserialize<JsonElement>(jsonContent);
                    string owner = data.GetProperty("Owner").GetString() ?? "";
                    DateTime creationTime = data.GetProperty("CreationTime").GetDateTime();
                    DateTime lastModificationTime = data.GetProperty("LastModificationTime").GetDateTime();
                    string fileName = Path.GetFileNameWithoutExtension(jsonFile) + ".jpg";

                    allMetadata.Add(new FileMetadata
                    {
                        FileName = fileName,
                        Owner = owner,
                        CreationTime = creationTime,
                        LastModificationTime = lastModificationTime
                    });
                }

                List<FileMetadata> result;

                switch (request.FilterType)
                {
                    case FilterType.ByModificationDate:
                        if (request.ModificationDate == null)
                        {
                            return BadRequest("ModificationDate is required for this filter.");
                        }
                        result = allMetadata.Where(f => f.LastModificationTime < request.ModificationDate).ToList();
                        break;

                    case FilterType.ByCreationDateDescending:
                        if (request.CreationDate == null)
                        {
                            return BadRequest("CreationDate is required for this filter.");
                        }
                        result = allMetadata.Where(f => f.CreationTime > request.CreationDate).OrderByDescending(f => f.CreationTime).ToList();
                        break;

                    case FilterType.ByCreationDateAscending:
                        if (request.CreationDate == null)
                        {
                            return BadRequest("CreationDate is required for this filter.");
                        }
                        result = allMetadata.Where(f => f.CreationTime > request.CreationDate).OrderBy(f => f.CreationTime).ToList();
                        break;

                    case FilterType.ByOwner:
                        if (string.IsNullOrWhiteSpace(request.Owner))
                        {
                            return BadRequest("Owner is required for this filter.");
                        }
                        result = allMetadata.Where(f => f.Owner == request.Owner).ToList();
                        break;

                    default:
                        return BadRequest("Invalid FilterType.");
                }

                var response = result.Select(f => new { FileName = f.FileName, Owner = f.Owner }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}