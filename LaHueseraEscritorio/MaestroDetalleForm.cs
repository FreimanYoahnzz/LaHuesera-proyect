using System;
using System.Data;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class MaestroDetalleForm : Form
    {
        private bool cargando = false;

        public MaestroDetalleForm()
        {
            InitializeComponent();
        }

        private void MaestroDetalleForm_Load(object sender, EventArgs e)
        {
            cargando = true;
            DataTable dtClientes = DB.consultarTabla(
                "SELECT Id, (Documento + ' - ' + Nombre + ' ' + Apellidos) AS ClienteNombre FROM Clientes ORDER BY Nombre");
            comboBoxCliente.DataSource = dtClientes;
            comboBoxCliente.DisplayMember = "ClienteNombre";
            comboBoxCliente.ValueMember = "Id";
            cargando = false;

            if (comboBoxCliente.SelectedValue != null)
            {
                CargarDetallePrestamos();
            }
        }

        private void comboBoxCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!cargando && comboBoxCliente.SelectedValue != null)
            {
                CargarDetallePrestamos();
            }
        }

        private void CargarDetallePrestamos()
        {
            if (int.TryParse(comboBoxCliente.SelectedValue?.ToString(), out int clienteId))
            {
                string sql = "SELECT P.Id AS [ID Préstamo], V.Codigo AS [Código Película], V.Nombre AS [Película], " +
                             "V.Genero AS [Género], P.FechaPrestamo AS [Fecha Préstamo], P.FechaDevolucion AS [Fecha Devolución], " +
                             "P.Estado FROM Prestamos P " +
                             "INNER JOIN Peliculas V ON P.PeliculaId = V.Id " +
                             "WHERE P.ClienteId = " + clienteId + " ORDER BY P.FechaPrestamo DESC";
                dataGridView1.DataSource = DB.consultarTabla(sql);
            }
        }
    }
}
