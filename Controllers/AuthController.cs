using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InmobiliariaAPI.Data;
using InmobiliariaAPI.DTOs;
using InmobiliariaAPI.Services;

namespace InmobiliariaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly JwtService _jwtService;

        public AuthController(DataContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO login)
        {
            if (string.IsNullOrEmpty(login.Email) || string.IsNullOrEmpty(login.Clave))
                return BadRequest(new { message = "Email y Clave son obligatorios." });

            var propietario = await _context.Propietarios
                .FirstOrDefaultAsync(p => p.Email == login.Email && p.Clave == login.Clave);

            if (propietario == null)
                return Unauthorized(new { message = "Credenciales incorrectas." });

            var token = _jwtService.GenerateToken(propietario.Id, propietario.Email);

            return Ok(new
            {
                message = "Login correcto",
                token,
                propietario = new
                {
                    propietario.Id,
                    propietario.Nombre,
                    propietario.Apellido,
                    propietario.Email
                }
            });
        }
    }
}
