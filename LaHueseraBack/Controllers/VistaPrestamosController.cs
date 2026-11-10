using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LaHueseraBack.Data;
using LaHueseraControlador.Entidades;

namespace LaHueseraBack.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VistaPrestamosController : ControllerBase
{
    private readonly DataContext _context;

    public VistaPrestamosController(DataContext context)
    {
        _context = context;
    }

    // GET: api/VistaPrestamos (Consulta la Vista SQL VW_PRESTAMOS_DETALLE)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VistaPrestamoDetalle>>> GetVistaPrestamos()
    {
        return await _context.VistaPrestamos
            .OrderByDescending(v => v.FechaPrestamo)
            .ToListAsync();
    }
}
