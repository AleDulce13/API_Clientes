using Microsoft.AspNetCore.Mvc;
using WebAPI.Data;
using WebAPI.DTOs;

namespace WebAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var usuario = _context.Usuarios.FirstOrDefault(x =>
                x.UsuarioNombre == request.Usuario &&
                x.Password == request.Password);

            if (usuario == null)
                return Unauthorized();

            return Ok(new
            {
                mensaje = "Acceso correcto"
            });
        }
    }
}

