using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LaHueseraBack.Data;
using LaHueseraControlador.Entidades;

namespace LaHueseraBack.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PeliculasController : ControllerBase
{
    private readonly DataContext _context;

    public PeliculasController(DataContext context)
    {
        _context = context;
    }

    // GET: api/Peliculas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pelicula>>> GetPeliculas()
    {
        return await _context.Peliculas.OrderBy(p => p.Codigo).ToListAsync();
    }

    // GET: api/Peliculas/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Pelicula>> GetPelicula(int id)
    {
        var pelicula = await _context.Peliculas.FindAsync(id);
        if (pelicula == null)
        {
            return NotFound();
        }
        return pelicula;
    }

    // GET: api/Peliculas/buscar?codigo=101&nombre=Huesera
    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<Pelicula>>> BuscarPeliculas([FromQuery] string? codigo, [FromQuery] string? nombre)
    {
        var query = _context.Peliculas.AsQueryable();

        if (!string.IsNullOrWhiteSpace(codigo))
        {
            var cod = codigo.Trim();
            query = query.Where(p => p.Codigo.Contains(cod) || p.Id.ToString() == cod);
        }

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var nom = nombre.Trim();
            query = query.Where(p => p.Nombre.Contains(nom));
        }

        return await query.OrderBy(p => p.Codigo).ToListAsync();
    }

    // PUT: api/Peliculas/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutPelicula(int id, Pelicula pelicula)
    {
        if (id != pelicula.Id)
        {
            return BadRequest();
        }

        _context.Entry(pelicula).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Peliculas.Any(e => e.Id == id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Peliculas
    [HttpPost]
    public async Task<ActionResult<Pelicula>> PostPelicula(Pelicula pelicula)
    {
        _context.Peliculas.Add(pelicula);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPelicula), new { id = pelicula.Id }, pelicula);
    }

    // DELETE: api/Peliculas/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePelicula(int id)
    {
        var pelicula = await _context.Peliculas.FindAsync(id);
        if (pelicula == null)
        {
            return NotFound();
        }

        _context.Peliculas.Remove(pelicula);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
