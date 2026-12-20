using System;
using System.Windows.Forms;

namespace ComercialElProgreso
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnProductos_Click(object sender, EventArgs e) { new frmProductos().ShowDialog(); }
        private void btnClientes_Click(object sender, EventArgs e) { new frmClientes().ShowDialog(); }
        private void btnVentas_Click(object sender, EventArgs e) { new frmVentas().ShowDialog(); }
        private void btnReportes_Click(object sender, EventArgs e) { new frmReportes().ShowDialog(); }
        private void btnSalir_Click(object sender, EventArgs e) { Close(); }
    }
}
