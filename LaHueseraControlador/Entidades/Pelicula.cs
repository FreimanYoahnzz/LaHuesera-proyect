using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaHueseraControlador.Entidades;

public class Pelicula
{
    public int Id { get; set; } // Clave primaria por defecto

    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [Display(Name = "Nombre de la Película")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Género")]
    public string Genero { get; set; } = string.Empty;

    public string Director { get; set; } = string.Empty;

    [Display(Name = "Año")]
    public int Anio { get; set; } = 2024;

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Precio Alquiler")]
    public decimal PrecioAlquiler { get; set; }

    // Ayuda: Solo manejar un ejemplar de cada película para facilitar el proceso
    public bool Disponible { get; set; } = true;
}
