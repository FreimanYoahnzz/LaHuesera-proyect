using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class RealizarPrestamo : Form
    {
        public RealizarPrestamo()
        {
            InitializeComponent();
        }

        private void RealizarPrestamo_Load(object sender, EventArgs e)
        {
            CargarCombosYTabla();
        }

        private void CargarCombosYTabla()
        {
            // Solo cargar películas cuyo ejemplar único esté disponible (Disponible = 1)
            DataTable dtPeliculas = DB.consultarTabla(
                "SELECT Id, (Codigo + ' - ' + Nombre) AS Descripcion FROM Peliculas WHERE Disponible = 1 ORDER BY Codigo");
            cbPelicula.DataSource = dtPeliculas;
            cbPelicula.DisplayMember = "Descripcion";
            cbPelicula.ValueMember = "Id";

            // Cargar clientes
            DataTable dtClientes = DB.consultarTabla(
                "SELECT Id, (Documento + ' - ' + Nombre + ' ' + Apellidos) AS NombreCompleto FROM Clientes ORDER BY Nombre");
            cbCliente.DataSource = dtClientes;
            cbCliente.DisplayMember = "NombreCompleto";
            cbCliente.ValueMember = "Id";

            // Cargar tabla de películas disponibles
            dgvDisponibles.DataSource = DB.consultarTabla(
                "SELECT Codigo AS [Código], Nombre AS [Película], Genero AS [Género], PrecioAlquiler AS [Precio] " +
                "FROM Peliculas WHERE Disponible = 1 ORDER BY Codigo");
        }

        private void btPrestar_Click(object sender, EventArgs e)
        {
            if (cbPelicula.SelectedValue == null)
            {
                MessageBox.Show("No hay películas seleccionadas o disponibles para prestar.");
                return;
            }
            if (cbCliente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            SqlConnection objConector = DB.conectar("LAHUESERA");
            if (objConector != null)
            {
                int peliculaId = Convert.ToInt32(cbPelicula.SelectedValue);
                int clienteId = Convert.ToInt32(cbCliente.SelectedValue);
                string obs = "'" + txObservaciones.Text.Trim().Replace("'", "''") + "'";

                // 1. Insertar el registro del préstamo en la tabla Prestamos
                string sqlInsert = "INSERT INTO Prestamos (PeliculaId, ClienteId, FechaPrestamo, Estado, Observaciones) " +
                                   "VALUES (" + peliculaId + ", " + clienteId + ", GETDATE(), 'Prestado', " + obs + ")";
                int regPrestamo = DB.operar(sqlInsert, objConector);

                // 2. Actualizar el ejemplar único de la película a Disponible = 0
                string sqlUpdatePelicula = "UPDATE Peliculas SET Disponible = 0 WHERE Id = " + peliculaId;
                int regPelicula = DB.operar(sqlUpdatePelicula, objConector);

                DB.cerrar(objConector);

                if (regPrestamo > 0 && regPelicula > 0)
                {
                    txObservaciones.Clear();
                    MessageBox.Show("Préstamo realizado exitosamente. El ejemplar único ha quedado marcado como Prestado.");
                    CargarCombosYTabla();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el préstamo.");
                }
            }
        }
    }
}
