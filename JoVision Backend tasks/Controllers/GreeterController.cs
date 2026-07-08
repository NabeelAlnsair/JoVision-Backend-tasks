using Microsoft.AspNetCore.Mvc;

namespace JoVision_Backend_Tasks.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GreeterController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get([FromQuery] string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                name = "Anonymous";
            }

            return Ok($"Hello {name}");
        }
    }
}