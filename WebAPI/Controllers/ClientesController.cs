using Microsoft.AspNetCore.Mvc;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [Route("api/clientes")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetClientes()
        {
            return Ok(_context.Clientes.ToList());
        }

        [HttpGet("{clave}")]
        public IActionResult Buscar(string clave)
        {
            var cliente = _context.Clientes.Find(clave);

            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }

        [HttpPost]
        public IActionResult Guardar(Cliente cliente)
        {
            var existe = _context.Clientes.Find(cliente.Clave);

            if (existe == null)
            {
                _context.Clientes.Add(cliente);
            }
            else
            {
                existe.Nombre = cliente.Nombre;
                existe.Edad = cliente.Edad;
                existe.FechaNacimiento = cliente.FechaNacimiento;
            }

            _context.SaveChanges();

            return Ok(cliente);
        }

        [HttpDelete("{clave}")]
        public IActionResult Eliminar(string clave)
        {
            var cliente = _context.Clientes.Find(clave);

            if (cliente == null)
                return NotFound();

            _context.Clientes.Remove(cliente);
            _context.SaveChanges();

            return Ok();
        }
    }
}
