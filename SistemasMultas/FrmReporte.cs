using SistemasMultasBLL;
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
    public partial class FrmReporte : Form
    {
        public FrmReporte()
        {
            InitializeComponent();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            var bll = new PagoBLL();
            var cll = new VehiculoBLL();

            label1.Text = bll.ObtenerTotalRecaudado().ToString("C");
            label2.Text = bll.ObtenerCantidadVehiculosQuePagaron().ToString();
            label3.Text = bll.ObtenerPromedioRecaudado().ToString("C");

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = cll.ObtenerVehiculosSinPago();
        }
    }
}
