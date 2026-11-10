using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class EntregarPelicula : Form
    {
        public EntregarPelicula()
        {
            InitializeComponent();
        }

        private void EntregarPelicula_Load(object sender, EventArgs e)
        {
            CargarPrestamosActivos();
        }

        private void CargarPrestamosActivos()
        {
            string sqlCombo = "SELECT P.Id, (V.Codigo + ' - ' + V.Nombre + ' (Cliente: ' + C.Nombre + ' ' + C.Apellidos + ')') AS Detalle " +
                              "FROM Prestamos P " +
                              "INNER JOIN Peliculas V ON P.PeliculaId = V.Id " +
                              "INNER JOIN Clientes C ON P.ClienteId = C.Id " +
                              "WHERE P.Estado = 'Prestado' ORDER BY P.FechaPrestamo DESC";
            DataTable dtCombo = DB.consultarTabla(sqlCombo);
            cbPrestamoActivo.DataSource = dtCombo;
            cbPrestamoActivo.DisplayMember = "Detalle";
            cbPrestamoActivo.ValueMember = "Id";

            string sqlGrid = "SELECT P.Id AS [ID Préstamo], V.Codigo AS [Código], V.Nombre AS [Película], " +
                             "(C.Nombre + ' ' + C.Apellidos) AS [Cliente], P.FechaPrestamo AS [Fecha Préstamo], P.Estado " +
                             "FROM Prestamos P " +
                             "INNER JOIN Peliculas V ON P.PeliculaId = V.Id " +
                             "INNER JOIN Clientes C ON P.ClienteId = C.Id " +
                             "WHERE P.Estado = 'Prestado'";
            dgvPrestados.DataSource = DB.consultarTabla(sqlGrid);
        }

        private void btEntregar_Click(object sender, EventArgs e)
        {
            if (cbPrestamoActivo.SelectedValue == null)
            {
                MessageBox.Show("No hay préstamos pendientes de entrega.");
                return;
            }

            SqlConnection objConector = DB.conectar("LAHUESERA");
            if (objConector != null)
            {
                int prestamoId = Convert.ToInt32(cbPrestamoActivo.SelectedValue);

                // 1. Liberar el ejemplar único de la película asociada al préstamo (Disponible = 1)
                string sqlLiberarPelicula = "UPDATE Peliculas SET Disponible = 1 " +
                                            "WHERE Id = (SELECT PeliculaId FROM Prestamos WHERE Id = " + prestamoId + ")";
                DB.operar(sqlLiberarPelicula, objConector);

                // 2. Actualizar el estado del préstamo a 'Devuelto' y registrar FechaDevolucion
                string sqlActualizarPrestamo = "UPDATE Prestamos SET Estado = 'Devuelto', FechaDevolucion = GETDATE() " +
                                               "WHERE Id = " + prestamoId;
                int numRegistros = DB.operar(sqlActualizarPrestamo, objConector);

                DB.cerrar(objConector);

                if (numRegistros > 0)
                {
                    MessageBox.Show("Entrega de película registrada correctamente. El ejemplar único vuelve a estar Disponible.");
                    CargarPrestamosActivos();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar la entrega.");
                }
            }
        }
    }
}
