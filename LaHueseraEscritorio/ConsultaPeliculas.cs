using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class ConsultaPeliculas : Form
    {
        public ConsultaPeliculas()
        {
            InitializeComponent();
        }

        private void ConsultaPeliculas_Load(object sender, EventArgs e)
        {
            CargarTodasLasPeliculas();
        }

        private void CargarTodasLasPeliculas()
        {
            string sql = "SELECT Codigo AS [Código], Nombre AS [Nombre Película], Genero AS [Género], " +
                         "Director, Anio AS [Año], PrecioAlquiler AS [Precio Alquiler], " +
                         "CASE WHEN Disponible = 1 THEN 'Disponible' ELSE 'Prestada' END AS [Estado Ejemplar] " +
                         "FROM Peliculas ORDER BY Codigo";
            dgvPeliculas.DataSource = DB.consultarTabla(sql);
        }

        // Consulta por Código de la Película usando Conexión Manual (Modelo.DB.conectar y Modelo.DB.consulta)
        private void btBuscarCodigo_Click(object sender, EventArgs e)
        {
            string cod = txCodigo.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(cod))
            {
                MessageBox.Show("Digite el código de la película a consultar.");
                return;
            }

            SqlConnection objConector = DB.conectar("LAHUESERA");
            if (objConector != null)
            {
                string sql = "SELECT Codigo AS [Código], Nombre AS [Nombre Película], Genero AS [Género], " +
                             "Director, Anio AS [Año], PrecioAlquiler AS [Precio Alquiler], " +
                             "CASE WHEN Disponible = 1 THEN 'Disponible' ELSE 'Prestada' END AS [Estado Ejemplar] " +
                             "FROM Peliculas WHERE Codigo = '" + cod + "' OR CAST(Id AS VARCHAR) = '" + cod + "'";

                SqlDataReader tabla = DB.consulta(sql, objConector);
                if (tabla != null)
                {
                    DataTable dt = new DataTable();
                    dt.Load(tabla);
                    dgvPeliculas.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No se encontró ninguna película con el código: " + cod);
                    }
                }
                DB.cerrar(objConector);
            }
        }

        // Consulta por Nombre de la Película usando Conexión Manual (Modelo.DB.conectar y Modelo.DB.consulta)
        private void btBuscarNombre_Click(object sender, EventArgs e)
        {
            string nom = txNombre.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(nom))
            {
                MessageBox.Show("Digite el nombre de la película a consultar.");
                return;
            }

            SqlConnection objConector = DB.conectar("LAHUESERA");
            if (objConector != null)
            {
                string sql = "SELECT Codigo AS [Código], Nombre AS [Nombre Película], Genero AS [Género], " +
                             "Director, Anio AS [Año], PrecioAlquiler AS [Precio Alquiler], " +
                             "CASE WHEN Disponible = 1 THEN 'Disponible' ELSE 'Prestada' END AS [Estado Ejemplar] " +
                             "FROM Peliculas WHERE Nombre LIKE '%" + nom + "%'";

                SqlDataReader tabla = DB.consulta(sql, objConector);
                if (tabla != null)
                {
                    DataTable dt = new DataTable();
                    dt.Load(tabla);
                    dgvPeliculas.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No se encontraron películas que coincidan con: " + nom);
                    }
                }
                DB.cerrar(objConector);
            }
        }

        private void btVerTodas_Click(object sender, EventArgs e)
        {
            txCodigo.Clear();
            txNombre.Clear();
            CargarTodasLasPeliculas();
        }
    }
}
