using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemasMultas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void vehiculoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new FrmVehiculo();
            frm.MdiParent = this;
            frm.Show();
        }

        private void multaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new FrmMulta();
            frm.MdiParent = this;
            frm.Show();
        }

        private void motivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new FrmMotivo();
            frm.MdiParent = this;
            frm.Show();
        }

        private void pagoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new FrmPago();
            frm.MdiParent = this;
            frm.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void reporteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new FrmReporte();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
