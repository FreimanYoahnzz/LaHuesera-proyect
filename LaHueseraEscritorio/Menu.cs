using System;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            ConfigurarPermisosPorRol();
        }

        private void ConfigurarPermisosPorRol()
        {
            this.Text = $"Video Tienda La Huesera - Maestro MDI | Usuario: {SesionActual.NombreCompleto} | Rol: {SesionActual.Rol}";
            this.toolStripStatusUsuario.Text = $"Usuario: {SesionActual.NombreCompleto} ({SesionActual.NombreUsuario}) | Rol: {SesionActual.Rol} | Validado por: {SesionActual.OrigenAutenticacion}";

            // Control de Acceso según Rol:
            // - Administrador: Acceso total (Consulta, Actualización, Novedades, Clientes/Vistas)
            // - Empleado: Acceso a Consulta y Novedades (Realizar préstamo y entrega), sin Actualización de Películas
            // - Cliente: Solo acceso a Consulta y Vista
            if (!SesionActual.EsAdministrador)
            {
                this.actualizacionToolStripMenuItem.Enabled = false;
                this.actualizacionToolStripMenuItem.Text = "Actualización (Solo Admin)";
            }

            if (!SesionActual.EsEmpleadoOAdmin)
            {
                this.novedadesToolStripMenuItem.Enabled = false;
                this.novedadesToolStripMenuItem.Text = "Novedades (Solo Admin/Empleado)";
                this.registrarClienteToolStripMenuItem.Enabled = false;
            }
        }

        // 1. PROCESO DE CONSULTA (Por código y por nombre de la película)
        private void consultaPeliculasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsultaPeliculas frm = new ConsultaPeliculas();
            frm.MdiParent = this;
            frm.Show();
        }

        // 2. PROCESOS DE ACTUALIZACIÓN (Ingresar, Cambiar datos y Eliminar una película)
        private void ingresarPeliculaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IngresarPelicula frm = new IngresarPelicula();
            frm.MdiParent = this;
            frm.Show();
        }

        private void cambiarDatosPeliculaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ActualizarPelicula frm = new ActualizarPelicula();
            frm.MdiParent = this;
            frm.Show();
        }

        private void eliminarPeliculaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EliminarPelicula frm = new EliminarPelicula();
            frm.MdiParent = this;
            frm.Show();
        }

        // 3. PROCESOS DE NOVEDADES (Realizar un préstamo y Entrega de la película)
        private void realizarPrestamoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RealizarPrestamo frm = new RealizarPrestamo();
            frm.MdiParent = this;
            frm.Show();
        }

        private void entregaPeliculaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EntregarPelicula frm = new EntregarPelicula();
            frm.MdiParent = this;
            frm.Show();
        }

        // 4. CLIENTES, MAESTRO-DETALLE Y VISTA
        private void registrarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RegistrarCliente frm = new RegistrarCliente();
            frm.MdiParent = this;
            frm.Show();
        }

        private void maestroDetalleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MaestroDetalleForm frm = new MaestroDetalleForm();
            frm.MdiParent = this;
            frm.Show();
        }

        private void vistaBDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VistaForm frm = new VistaForm();
            frm.MdiParent = this;
            frm.Show();
        }

        // 5. SALIR
        private void cambiarUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void salirToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
