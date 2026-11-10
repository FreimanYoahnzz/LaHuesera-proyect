using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class ActualizarPelicula : Form
    {
        public ActualizarPelicula()
        {
            InitializeComponent();
        }

        private void btBuscar_Click(object sender, EventArgs e)
        {
            string cod = txCodigo.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(cod))
            {
                MessageBox.Show("Ingrese el código de la película para cargar sus datos.");
                return;
            }

            SqlConnection conn = DB.conectarSilencioso("LAHUESERA");
            if (conn != null)
            {
                string sql = "SELECT Codigo, Nombre, Genero, Director, Anio, PrecioAlquiler FROM Peliculas " +
                             "WHERE Codigo = '" + cod + "' OR CAST(Id AS VARCHAR) = '" + cod + "'";
                SqlDataReader dr = DB.consulta(sql, conn);
                if (dr != null && dr.Read())
                {
                    txCodigo.Text = dr["Codigo"].ToString();
                    txNombre.Text = dr["Nombre"].ToString();
                    cbGenero.Text = dr["Genero"].ToString();
                    txDirector.Text = dr["Director"].ToString();
                    txAnio.Text = dr["Anio"].ToString();
                    txPrecio.Text = Convert.ToDecimal(dr["PrecioAlquiler"]).ToString("0.##");
                }
                else
                {
                    MessageBox.Show("Película no encontrada.");
                }
                DB.cerrar(conn);
            }
        }

        private void btActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txCodigo.Text))
            {
                MessageBox.Show("Digite el código de la película a actualizar.");
                return;
            }

            SqlConnection objConector = DB.conectar("LAHUESERA");
            if (objConector != null)
            {
                string codRaw = txCodigo.Text.Trim().Replace("'", "''");
                string nom = "'" + txNombre.Text.Trim().Replace("'", "''") + "'";
                string gen = "'" + cbGenero.Text.Trim().Replace("'", "''") + "'";
                string dir = "'" + txDirector.Text.Trim().Replace("'", "''") + "'";
                int anio = int.TryParse(txAnio.Text.Trim(), out int a) ? a : 2024;
                decimal precio = decimal.TryParse(txPrecio.Text.Trim(), out decimal p) ? p : 8000;

                string sql = "UPDATE Peliculas SET Nombre=" + nom +
                             ", Genero=" + gen +
                             ", Director=" + dir +
                             ", Anio=" + anio +
                             ", PrecioAlquiler=" + precio.ToString(CultureInfo.InvariantCulture) +
                             " WHERE Codigo='" + codRaw + "' OR CAST(Id AS VARCHAR)='" + codRaw + "'";

                int numRegistros = DB.operar(sql, objConector);

                if (numRegistros > 0)
                {
                    txCodigo.Clear();
                    txNombre.Clear();
                    txDirector.Clear();
                    MessageBox.Show("Datos de la película actualizados correctamente.");
                }
                else
                {
                    MessageBox.Show("Película no encontrada.");
                }

                DB.cerrar(objConector);
            }
        }
    }
}
