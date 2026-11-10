using System.ComponentModel.DataAnnotations;

namespace LaHueseraControlador.Entidades;

public class Cliente
{
    public int Id { get; set; }

    [Display(Name = "Documento / Cédula")]
    public string Documento { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = string.Empty;

    [Display(Name = "Dirección")]
    public string Direccion { get; set; } = string.Empty;

    public string NombreCompleto => $"{Nombre} {Apellidos}".Trim();
}
