using System.ComponentModel.DataAnnotations;

namespace LaHueseraControlador.Entidades;

public class Prestamo
{
    public int Id { get; set; }

    public int PeliculaId { get; set; }
    public Pelicula? Pelicula { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    [Display(Name = "Fecha Préstamo")]
    public DateTime FechaPrestamo { get; set; } = DateTime.Now;

    [Display(Name = "Fecha Devolución")]
    public DateTime? FechaDevolucion { get; set; }

    // 'Prestado' o 'Devuelto'
    public string Estado { get; set; } = "Prestado";

    public string? Observaciones { get; set; } = string.Empty;
}
