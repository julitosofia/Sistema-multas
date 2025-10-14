using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemasMultasBE;
using SistemasMultasBLL;
using SistemasMultasDAL;

namespace SistemasMultas
{
    public partial class FrmMulta : Form
    {
        public FrmMulta()
        {
            InitializeComponent();
        }
        private void CargarGrilla()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = new MultaBLL().ObtenerTodos();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var multa = new MultaBE
                {
                    IdMulta = Convert.ToInt32(txtIdMulta.Text),
                    Descripcion = txtDescripcion.Text,
                    PrecioMulta = Convert.ToDecimal(txtPrecioMulta.Text)
                };
                new MultaBLL().Registrar(multa);
                MessageBox.Show("multa registrada correctamente.");
                CargarGrilla();
            }
            catch(Exception ep)
            {
                MessageBox.Show("Error" + ep);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                var multa = new MultaBE
                {
                    IdMulta = Convert.ToInt32(txtIdMulta.Text),
                    Descripcion = txtDescripcion.Text,
                    PrecioMulta = Convert.ToDecimal(txtPrecioMulta.Text)
                };
                new MultaBLL().Modificar(multa);
                MessageBox.Show("multa modificada correctamente.");
                CargarGrilla();
            }
            catch (Exception ep)
            {
                MessageBox.Show("Error" + ep);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var id = Convert.ToInt32(txtIdMulta.Text);
            var confirm = MessageBox.Show("Desea eliminar la multa?", "Confirmar", MessageBoxButtons.YesNo);
            if(confirm == DialogResult.Yes)
            {
                new MultaBLL().Eliminar(id);
                MessageBox.Show("Multa eliminada correctamente.");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex>=0)
            {
                var fila = dataGridView1.Rows[e.RowIndex];
                txtIdMulta.Text = fila.Cells["IdMulta"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtPrecioMulta.Text = fila.Cells["PrecioMulta"].Value.ToString();
            }
        }

        private void FrmMulta_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }
    }
}
