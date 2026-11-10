using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LaHueseraBack.Data;
using LaHueseraControlador.Entidades;

namespace LaHueseraBack.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsuariosController : ControllerBase
{
    private readonly DataContext _context;

    public UsuariosController(DataContext context)
    {
        _context = context;
    }

    // POST: api/Usuarios/login (Control de acceso con roles contactado con el API)
    [HttpPost("login")]
    public async Task<ActionResult<Usuario>> Login([FromBody] LoginDTO credenciales)
    {
        if (string.IsNullOrWhiteSpace(credenciales.NombreUsuario) || string.IsNullOrWhiteSpace(credenciales.Clave))
        {
            return BadRequest("Debe ingresar usuario y clave.");
        }

        var user = credenciales.NombreUsuario.Trim().ToUpper();
        var pass = credenciales.Clave.Trim();

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario.ToUpper() == user && u.Clave == pass);

        if (usuario == null)
        {
            return Unauthorized("Usuario o clave incorrectos.");
        }

        return Ok(usuario);
    }

    // GET: api/Usuarios
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
    {
        return await _context.Usuarios.ToListAsync();
    }

    // POST: api/Usuarios
    [HttpPost]
    public async Task<ActionResult<Usuario>> PostUsuario(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return Ok(usuario);
    }
}
