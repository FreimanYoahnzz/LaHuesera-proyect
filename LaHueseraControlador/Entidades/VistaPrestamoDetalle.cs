using System.ComponentModel.DataAnnotations.Schema;

namespace LaHueseraControlador.Entidades;

public class VistaPrestamoDetalle
{
    public int PrestamoId { get; set; }
    public string CodigoPelicula { get; set; } = string.Empty;
    public string NombrePelicula { get; set; } = string.Empty;
    public string Genero { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecioAlquiler { get; set; }

    public string DocumentoCliente { get; set; } = string.Empty;
    public string NombreCliente { get; set; } = string.Empty;
    public string TelefonoCliente { get; set; } = string.Empty;
    public DateTime FechaPrestamo { get; set; }
    public DateTime? FechaDevolucion { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;
}
