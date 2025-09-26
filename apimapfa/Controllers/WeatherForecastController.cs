using Microsoft.AspNetCore.Mvc;

namespace apimapfa.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RastreoController : ControllerBase
    {
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok(new { status = "ok", message = "API apimapfa funcionando 🚀" });
        }
    }
}

