using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class RegistrarCliente : Form
    {
        public RegistrarCliente()
        {
            InitializeComponent();
        }

        private void RegistrarCliente_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = DB.consultarTabla(
                "SELECT Documento AS [Cédula / DNI], Nombre, Apellidos, Telefono AS [Teléfono], Direccion AS [Dirección] FROM Clientes ORDER BY Nombre");
        }

        private void btGuardarCliente_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txDocumento.Text) || string.IsNullOrWhiteSpace(txNombre.Text))
            {
                MessageBox.Show("Documento y Nombre son obligatorios.");
                return;
            }

            SqlConnection objConector = DB.conectar("LAHUESERA");
            if (objConector != null)
            {
                string doc = "'" + txDocumento.Text.Trim().Replace("'", "''") + "'";
                string nom = "'" + txNombre.Text.Trim().Replace("'", "''") + "'";
                string ape = "'" + txApellidos.Text.Trim().Replace("'", "''") + "'";
                string tel = "'" + txTelefono.Text.Trim().Replace("'", "''") + "'";
                string dir = "'" + txDireccion.Text.Trim().Replace("'", "''") + "'";

                string sql = "INSERT INTO Clientes (Documento, Nombre, Apellidos, Telefono, Direccion) " +
                             "VALUES (" + doc + "," + nom + "," + ape + "," + tel + "," + dir + ")";

                int numRegistros = DB.operar(sql, objConector);
                DB.cerrar(objConector);

                if (numRegistros > 0)
                {
                    txDocumento.Clear();
                    txNombre.Clear();
                    txApellidos.Clear();
                    txTelefono.Clear();
                    txDireccion.Clear();
                    MessageBox.Show("Cliente registrado correctamente.");
                    CargarClientes();
                }
                else
                {
                    MessageBox.Show("No se pudo ingresar el cliente.");
                }
            }
        }
    }
}
