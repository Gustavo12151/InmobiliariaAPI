using Microsoft.AspNetCore.Mvc;

namespace InmobiliariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("✅ La API Inmobiliaria está funcionando correctamente.");
        }
    }
}