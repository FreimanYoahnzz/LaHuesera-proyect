using System;
using System.Windows.Forms;
using LaHueseraEscritorio.Modelo;

namespace LaHueseraEscritorio
{
    public partial class VistaForm : Form
    {
        public VistaForm()
        {
            InitializeComponent();
        }

        private void VistaForm_Load(object sender, EventArgs e)
        {
            vistaBindingSource.DataSource = DB.consultarTabla("SELECT * FROM VW_PRESTAMOS_DETALLE ORDER BY FechaPrestamo DESC");
            dgvVista.DataSource = vistaBindingSource;
        }
    }
}
