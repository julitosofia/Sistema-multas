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
    public partial class FrmMotivo : Form
    {
        public FrmMotivo()
        {
            InitializeComponent();
        }
        private void CargarGrilla()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = new MotivoBLL().ObtenerTodos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var motivo = new MotivoBE
                {
                    IdMotivo = Convert.ToInt32(txtIdMotivo.Text),
                    Descripcion = txtDescripcion.Text,
                    Valor = Convert.ToDecimal(txtValor.Text)
                };
                new MotivoBLL().Registrar(motivo);
                MessageBox.Show("Motivo ingresado correctamente.");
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
                var motivo = new MotivoBE
                {
                    IdMotivo = Convert.ToInt32(txtIdMotivo.Text),
                    Descripcion = txtDescripcion.Text,
                    Valor = Convert.ToDecimal(txtValor.Text)
                };
                new MotivoBLL().Modificar(motivo);
                MessageBox.Show("Motivo modificado correctamente.");
                CargarGrilla();
            }
            catch (Exception ep)
            {
                MessageBox.Show("Error" + ep);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var id = Convert.ToInt32(txtIdMotivo.Text);
            var confirm = MessageBox.Show("Desea eliminar el motivo?", "Confirmar", MessageBoxButtons.YesNo);
            if(confirm == DialogResult.Yes)
            {
                new MotivoBLL().Eliminar(id);
                MessageBox.Show("Motivo eliminado correctamente");
                CargarGrilla();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex>=0)
            {
                var fila = dataGridView1.Rows[e.RowIndex];
                txtIdMotivo.Text = fila.Cells["IdMotivo"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtValor.Text = fila.Cells["Valor"].Value.ToString();
            }
        }

        private void FrmMotivo_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }
    }
}
