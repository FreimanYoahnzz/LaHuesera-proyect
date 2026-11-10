using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class EliminarPelicula : Form
    {
        public EliminarPelicula()
        {
            InitializeComponent();
        }

        private void EliminarPelicula_Load(object sender, EventArgs e)
        {
            CargarCatalogo();
        }

        private void CargarCatalogo()
        {
            dgvCatalogo.DataSource = DB.consultarTabla(
                "SELECT Codigo AS [Código], Nombre AS [Nombre Película], Genero AS [Género], " +
                "CASE WHEN Disponible = 1 THEN 'Disponible' ELSE 'Prestada' END AS [Estado] FROM Peliculas ORDER BY Codigo");
        }

        private void btEliminar_Click(object sender, EventArgs e)
        {
            string cod = txCodigo.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(cod))
            {
                MessageBox.Show("Digite el código de la película que desea eliminar.");
                return;
            }

            SqlConnection objConector = DB.conectar("LAHUESERA");
            if (objConector != null)
            {
                string sql = "DELETE FROM Peliculas WHERE Codigo='" + cod + "' OR CAST(Id AS VARCHAR)='" + cod + "'";
                int numRegistros = DB.operar(sql, objConector);

                if (numRegistros > 0)
                {
                    txCodigo.Clear();
                    MessageBox.Show("Película eliminada correctamente del catálogo.");
                    CargarCatalogo();
                }
                else
                {
                    MessageBox.Show("No se encontró ninguna película con ese código.");
                }

                DB.cerrar(objConector);
            }
        }
    }
}
