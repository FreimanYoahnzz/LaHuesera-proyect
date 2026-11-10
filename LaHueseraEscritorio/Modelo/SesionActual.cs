using System;

namespace LaHueseraEscritorio.Modelo
{
    public static class SesionActual
    {
        public static string NombreUsuario { get; set; } = "";
        public static string NombreCompleto { get; set; } = "";
        public static string Rol { get; set; } = "";
        public static string OrigenAutenticacion { get; set; } = "API";

        public static bool EsAdministrador =>
            string.Equals(Rol, "Administrador", StringComparison.OrdinalIgnoreCase);

        public static bool EsEmpleadoOAdmin =>
            EsAdministrador || string.Equals(Rol, "Empleado", StringComparison.OrdinalIgnoreCase);
    }
}
