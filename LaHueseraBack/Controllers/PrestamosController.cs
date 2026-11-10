using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LaHueseraBack.Data;
using LaHueseraControlador.Entidades;

namespace LaHueseraBack.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PrestamosController : ControllerBase
{
    private readonly DataContext _context;

    public PrestamosController(DataContext context)
    {
        _context = context;
    }

    // GET: api/Prestamos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Prestamo>>> GetPrestamos()
    {
        return await _context.Prestamos
            .Include(p => p.Pelicula)
            .Include(p => p.Cliente)
            .OrderByDescending(p => p.FechaPrestamo)
            .ToListAsync();
    }

    // GET: api/Prestamos/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Prestamo>> GetPrestamo(int id)
    {
        var prestamo = await _context.Prestamos
            .Include(p => p.Pelicula)
            .Include(p => p.Cliente)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (prestamo == null)
        {
            return NotFound();
        }
        return prestamo;
    }

    // GET: api/Prestamos/cliente/1 (Para Maestro-Detalle de B de D por Cliente)
    [HttpGet("cliente/{clienteId:int}")]
    public async Task<ActionResult<IEnumerable<Prestamo>>> GetPrestamosPorCliente(int clienteId)
    {
        return await _context.Prestamos
            .Include(p => p.Pelicula)
            .Include(p => p.Cliente)
            .Where(p => p.ClienteId == clienteId)
            .OrderByDescending(p => p.FechaPrestamo)
            .ToListAsync();
    }

    // GET: api/Prestamos/pelicula/1 (Para Maestro-Detalle de B de D por Película)
    [HttpGet("pelicula/{peliculaId:int}")]
    public async Task<ActionResult<IEnumerable<Prestamo>>> GetPrestamosPorPelicula(int peliculaId)
    {
        return await _context.Prestamos
            .Include(p => p.Pelicula)
            .Include(p => p.Cliente)
            .Where(p => p.PeliculaId == peliculaId)
            .OrderByDescending(p => p.FechaPrestamo)
            .ToListAsync();
    }

    // POST: api/Prestamos (Realizar un préstamo - maneja 1 ejemplar por película)
    [HttpPost]
    public async Task<ActionResult<Prestamo>> PostPrestamo(Prestamo prestamo)
    {
        var pelicula = await _context.Peliculas.FindAsync(prestamo.PeliculaId);
        if (pelicula == null)
        {
            return BadRequest("La película seleccionada no existe.");
        }

        if (!pelicula.Disponible)
        {
            return BadRequest("El ejemplar único de esta película ya se encuentra prestado.");
        }

        prestamo.Pelicula = null;
        prestamo.Cliente = null;
        prestamo.FechaPrestamo = DateTime.Now;
        prestamo.FechaDevolucion = null;
        prestamo.Estado = "Prestado";

        pelicula.Disponible = false;

        _context.Prestamos.Add(prestamo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPrestamo), new { id = prestamo.Id }, prestamo);
    }

    // PUT: api/Prestamos/entregar/5 (Entrega / Devolución de película)
    [HttpPut("entregar/{id:int}")]
    public async Task<IActionResult> EntregarPelicula(int id)
    {
        var prestamo = await _context.Prestamos.FindAsync(id);
        if (prestamo == null)
        {
            return NotFound();
        }

        prestamo.Estado = "Devuelto";
        prestamo.FechaDevolucion = DateTime.Now;

        var pelicula = await _context.Peliculas.FindAsync(prestamo.PeliculaId);
        if (pelicula != null)
        {
            pelicula.Disponible = true;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Prestamos/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePrestamo(int id)
    {
        var prestamo = await _context.Prestamos.FindAsync(id);
        if (prestamo == null)
        {
            return NotFound();
        }

        if (prestamo.Estado == "Prestado")
        {
            var pelicula = await _context.Peliculas.FindAsync(prestamo.PeliculaId);
            if (pelicula != null)
            {
                pelicula.Disponible = true;
            }
        }

        _context.Prestamos.Remove(prestamo);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
