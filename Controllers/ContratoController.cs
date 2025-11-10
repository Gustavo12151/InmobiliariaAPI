using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InmobiliariaAPI.Data;
using System.Security.Claims;

namespace InmobiliariaAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ContratoController : ControllerBase
    {
        private readonly DataContext _context;

        public ContratoController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("porInmueble/{idInmueble}")]
        public async Task<IActionResult> GetContratosPorInmueble(int idInmueble)
        {
            var propietarioId = int.Parse(User.FindFirstValue("id"));

            var contratos = await _context.Contratos
                .Include(c => c.Inquilino)
                .Include(c => c.Inmueble)
                .Include(c => c.Pagos)
                .Where(c => c.Inmueble.PropietarioId == propietarioId && c.Inmueble.Id == idInmueble)
                .ToListAsync();

            if (!contratos.Any())
                return NotFound(new { message = "No se encontraron contratos para este inmueble." });

            return Ok(contratos);
        }
    }
}
