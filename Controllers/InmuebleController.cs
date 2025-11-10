using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InmobiliariaAPI.Data;
using InmobiliariaAPI.Models;
using System.Security.Claims;

namespace InmobiliariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔒 Requiere token
    public class InmuebleController : ControllerBase
    {
        private readonly DataContext _context;

        public InmuebleController(DataContext context)
        {
            _context = context;
        }

        // ✅ 1. Listar inmuebles del propietario autenticado
        [HttpGet("mios")]
        public async Task<IActionResult> GetInmuebles()
        {
            var idPropietario = int.Parse(User.FindFirstValue("id")!);

            var inmuebles = await _context.Inmuebles
                .Where(i => i.PropietarioId == idPropietario)
                .ToListAsync();

            return Ok(inmuebles);
        }

        // ✅ 2. Habilitar / Deshabilitar un inmueble
        [HttpPut("toggle/{id}")]
        public async Task<IActionResult> ToggleHabilitacion(int id)
        {
            var idPropietario = int.Parse(User.FindFirstValue("id")!);

            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == id && i.PropietarioId == idPropietario);

            if (inmueble == null)
                return NotFound(new { message = "Inmueble no encontrado o no pertenece al propietario." });

            inmueble.Habilitado = !inmueble.Habilitado;

            _context.Inmuebles.Update(inmueble);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = inmueble.Habilitado ? "Inmueble habilitado." : "Inmueble deshabilitado.",
                inmueble.Id,
                inmueble.Habilitado
            });
        }

        // ✅ 3. Agregar un nuevo inmueble (por defecto deshabilitado)
        [HttpPost("nuevo")]
        public async Task<IActionResult> AgregarInmueble([FromBody] Inmueble nuevo)
        {
            var idPropietario = int.Parse(User.FindFirstValue("id")!);

            nuevo.PropietarioId = idPropietario;
            nuevo.Habilitado = false; // siempre se crea deshabilitado

            _context.Inmuebles.Add(nuevo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Inmueble agregado correctamente (por defecto deshabilitado).", nuevo });
        }
    }
}
