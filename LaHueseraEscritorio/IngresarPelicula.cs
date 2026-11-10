using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class IngresarPelicula : Form
    {
        public IngresarPelicula()
        {
            InitializeComponent();
        }

        private void btIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txCodigo.Text) || string.IsNullOrWhiteSpace(txNombre.Text))
            {
                MessageBox.Show("El Código y el Nombre de la película son obligatorios.");
                return;
            }

            SqlConnection objConector = DB.conectar("LAHUESERA");
            if (objConector != null)
            {
                string codigo = "'" + txCodigo.Text.Trim().Replace("'", "''") + "'";
                string nombre = "'" + txNombre.Text.Trim().Replace("'", "''") + "'";
                string genero = "'" + cbGenero.Text.Trim().Replace("'", "''") + "'";
                string director = "'" + txDirector.Text.Trim().Replace("'", "''") + "'";
                int anio = int.TryParse(txAnio.Text.Trim(), out int a) ? a : 2024;
                decimal precio = decimal.TryParse(txPrecio.Text.Trim(), out decimal p) ? p : 8000;

                // Se ingresa con Disponible = 1 (1 ejemplar único en tienda)
                string sql = "INSERT INTO Peliculas (Codigo, Nombre, Genero, Director, Anio, PrecioAlquiler, Disponible) " +
                             "VALUES (" + codigo + "," + nombre + "," + genero + "," + director + "," + anio + "," +
                             precio.ToString(CultureInfo.InvariantCulture) + ", 1)";

                int numRegistros = DB.operar(sql, objConector);

                if (numRegistros > 0)
                {
                    txCodigo.Clear();
                    txNombre.Clear();
                    txDirector.Clear();
                    txAnio.Text = "2024";
                    txPrecio.Text = "8000";
                    MessageBox.Show("Película ingresada correctamente (1 ejemplar disponible).");
                }
                else
                {
                    MessageBox.Show("La película no pudo ser ingresada (verifique que el código no esté repetido).");
                }

                DB.cerrar(objConector);
            }
        }
    }
}
