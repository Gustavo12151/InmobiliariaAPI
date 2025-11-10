using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InmobiliariaAPI.Data;
using System.Security.Claims;
using InmobiliariaAPI.Models;
using InmobiliariaAPI.DTOs;

namespace InmobiliariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔒 Todos los endpoints requieren token
    public class PropietarioController : ControllerBase
    {
        private readonly DataContext _context;

        public PropietarioController(DataContext context)
        {
            _context = context;
        }

        // ✅ 1. Ver perfil del propietario logueado
        [HttpGet("perfil")]
        public async Task<IActionResult> GetPerfil()
        {
            var idPropietario = int.Parse(User.FindFirstValue("id")!);
            var propietario = await _context.Propietarios
                .FirstOrDefaultAsync(p => p.Id == idPropietario);

            if (propietario == null)
                return NotFound(new { message = "Propietario no encontrado." });

            return Ok(new
            {
                propietario.Id,
                propietario.Nombre,
                propietario.Apellido,
                propietario.Email,
                propietario.Telefono,
              
            });
        }

        // ✅ 2. Editar perfil
       [HttpPut("editar")]
public async Task<IActionResult> EditarPerfil([FromBody] EditarPropietarioDTO datos)
{
    var idPropietario = int.Parse(User.FindFirstValue("id")!);
    var propietario = await _context.Propietarios.FindAsync(idPropietario);

    if (propietario == null)
        return NotFound(new { message = "Propietario no encontrado." });

    // Actualizamos solo los campos que llegan
    if (!string.IsNullOrEmpty(datos.Nombre))
        propietario.Nombre = datos.Nombre;
    if (!string.IsNullOrEmpty(datos.Apellido))
        propietario.Apellido = datos.Apellido;
    if (!string.IsNullOrEmpty(datos.Telefono))
        propietario.Telefono = datos.Telefono;
   

    _context.Propietarios.Update(propietario);
    await _context.SaveChangesAsync();

    return Ok(new { message = "Perfil actualizado correctamente." });
}


        // ✅ 3. Cambiar contraseña
        [HttpPut("cambiar-clave")]
        public async Task<IActionResult> CambiarClave([FromBody] CambiarClaveDTO dto)
        {
            var idPropietario = int.Parse(User.FindFirstValue("id")!);
            var propietario = await _context.Propietarios.FindAsync(idPropietario);

            if (propietario == null)
                return NotFound(new { message = "Propietario no encontrado." });

            if (dto.ClaveActual != propietario.Clave)
                return BadRequest(new { message = "La clave actual no es correcta." });

            propietario.Clave = dto.NuevaClave;
            _context.Propietarios.Update(propietario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Contraseña cambiada correctamente." });
        }
    }

    // DTO para cambio de clave
    public class CambiarClaveDTO
    {
        public string ClaveActual { get; set; }
        public string NuevaClave { get; set; }
    }
}
