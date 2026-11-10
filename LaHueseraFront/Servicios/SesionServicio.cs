using LaHueseraControlador.Entidades;

namespace LaHueseraFront.Servicios;

public class SesionServicio
{
    public Usuario? UsuarioActual { get; private set; }

    public bool EstaAutenticado => UsuarioActual != null;

    public bool EsAdmin => UsuarioActual?.Rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase) == true;

    public bool EsEmpleadoOAdmin => EsAdmin || UsuarioActual?.Rol.Equals("Empleado", StringComparison.OrdinalIgnoreCase) == true;

    public event Action? OnChange;

    public void IniciarSesion(Usuario usuario)
    {
        UsuarioActual = usuario;
        OnChange?.Invoke();
    }

    public void CerrarSesion()
    {
        UsuarioActual = null;
        OnChange?.Invoke();
    }
}
