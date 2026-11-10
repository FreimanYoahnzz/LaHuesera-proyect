using System.ComponentModel.DataAnnotations;

namespace LaHueseraControlador.Entidades;

public class Usuario
{
    public int Id { get; set; }

    [Display(Name = "Usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    public string Clave { get; set; } = string.Empty;

    // Roles: 'Administrador', 'Empleado', 'Cliente'
    public string Rol { get; set; } = "Empleado";

    [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = string.Empty;
}
