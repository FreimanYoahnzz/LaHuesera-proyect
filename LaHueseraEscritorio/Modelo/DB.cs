using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LaHueseraEscritorio.Modelo
{
    public class DB
    {
        // Conexión manual a la base de datos en Azure SQL (autenticación de SQL Server)
        private static string cadenaServidor = "Server=tcp:servidor-lahuesera-itm.database.windows.net,1433;User ID=adminhuesera;Password=la_huesera2026;Encrypt=True;TrustServerCertificate=False;Connection Timeout=60;";

        // Metodo para establecer la ruta (Conexión Manual igual al modelo de clase)
        public static SqlConnection conectar(string nomBD)
        {
            SqlConnection objConectar = new SqlConnection(
                cadenaServidor + "Initial Catalog=" + nomBD + ";");
            try
            {
                objConectar.Open();
                MessageBox.Show("Se realizo la conexion...");
                return objConectar;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fallo la conexión " + ex.ToString());
                return null;
            }
        }

        // Sobrecarga silenciosa para cargar tablas y combos al abrir formularios sin interrumpir
        public static SqlConnection conectarSilencioso(string nomBD = "LAHUESERA")
        {
            SqlConnection objConectar = new SqlConnection(
                cadenaServidor + "Initial Catalog=" + nomBD + ";");
            try
            {
                objConectar.Open();
                return objConectar;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fallo la conexión " + ex.Message);
                return null;
            }
        }

        // Metodo para realizar consultas en sql
        public static SqlDataReader consulta(string conSQL, SqlConnection objConectar)
        {
            try
            {
                // comando para realizar la consulta(conSQL), con obj conector (objConectar)
                SqlCommand comando = new SqlCommand(conSQL, objConectar);

                // Aca ejecuta la consulta mandada y devuelve una tabla
                SqlDataReader tabla = comando.ExecuteReader();
                return tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fallo la consulta " + ex.ToString());
                return null;
            }
        }

        // Metodo auxiliar para llenar DataGridViews y ComboBoxes con conexión manual
        public static DataTable consultarTabla(string conSQL)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = conectarSilencioso("LAHUESERA");
            if (conn != null)
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(conSQL, conn);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar datos: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            return dt;
        }

        // Este metodo actualiza la tabla (INSERT, UPDATE, DELETE), devuelve un numero de registros afectados
        public static int operar(string conSQL, SqlConnection conector)
        {
            int num = 0;

            try
            {
                SqlCommand comando = new SqlCommand(conSQL, conector);
                num = comando.ExecuteNonQuery();
                return num;
            }
            catch (SqlException e)
            {
                MessageBox.Show("Fallo la consulta " + e.ToString());
                return -1;
            }
        }

        // Metodo para cerrar, solo es cerrar el objeto conector
        public static void cerrar(SqlConnection conector)
        {
            try
            {
                if (conector != null && conector.State != ConnectionState.Closed)
                {
                    conector.Close();
                }
            }
            catch (SqlException) { }
        }
    }
}
