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
    public partial class FrmVehiculo : Form
    {
        public FrmVehiculo()
        {
            InitializeComponent();
        }
        private void CargarGrilla()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = new VehiculoBLL().ObtenerTodos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var vehiculo = new VehiculoBE
                {
                    NroVehiculo = Convert.ToInt32(txtNroVehiculo.Text),
                    NombreConductor = txtNombreConductor.Text,
                    TipoVehiculo = txtTipoVehiculo.Text,
                    Patente = Convert.ToInt32(txtPatente.Text)
                };
                new VehiculoBLL().Registrar(vehiculo);
                MessageBox.Show("Vehiculo agregado correctamente");
                CargarGrilla();
            }
            catch(Exception ep)
            {
                MessageBox.Show("Error." + ep);
            }

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                var vehiculo = new VehiculoBE
                {
                    NroVehiculo = Convert.ToInt32(txtNroVehiculo.Text),
                    NombreConductor = txtNombreConductor.Text,
                    TipoVehiculo = txtTipoVehiculo.Text,
                    Patente = Convert.ToInt32(txtPatente.Text)
                };
                new VehiculoBLL().Modificar(vehiculo);
                MessageBox.Show("Vehiculo modificado correctamente.");
                CargarGrilla();
            }
            catch(Exception ep)
            {
                MessageBox.Show("Error." + ep);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var id = Convert.ToInt32(txtNroVehiculo.Text);
            var confirm = MessageBox.Show("Desea eliminar el vehiculo?", "Confirmar", MessageBoxButtons.YesNo);
            if(confirm == DialogResult.Yes)
            {
                new VehiculoBLL().Eliminar(id);
                MessageBox.Show("Vehiculo eliminado correctamente");
                CargarGrilla();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex>=0)
            {
                var fila = dataGridView1.Rows[e.RowIndex];
                txtNroVehiculo.Text = fila.Cells["NroVehiculo"].Value.ToString();
                txtNombreConductor.Text = fila.Cells["NombreConductor"].Value.ToString();
                txtTipoVehiculo.Text = fila.Cells["TipoVehiculo"].Value.ToString();
                txtPatente.Text = fila.Cells["Patente"].Value.ToString();
            }
        }

        private void FrmVehiculo_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }
    }
}
