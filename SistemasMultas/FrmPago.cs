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
    public partial class FrmPago : Form
    {
        public FrmPago()
        {
            InitializeComponent();
        }
        private void CargarGrilla()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = new PagoBLL().ObtenerTodos();
        }
        private void CargarCombos()
        {
            cmbNroVehiculo.DataSource = new VehiculoBLL().ObtenerTodos();
            cmbNroVehiculo.DisplayMember = "NombreConductor";
            cmbNroVehiculo.ValueMember = "NroVehiculo";

            cmbIdMotivo.DataSource = new MotivoBLL().ObtenerTodos();
            cmbIdMotivo.DisplayMember = "Descripcion";
            cmbIdMotivo.ValueMember = "IdMotivo";

            cmbIdMulta.DataSource = new MultaBLL().ObtenerTodos();
            cmbIdMulta.DisplayMember = "Descripcion";
            cmbIdMulta.ValueMember = "IdMulta";
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var pago = new PagoBE
                {
                    NroPago = Convert.ToInt32(txtNroPago.Text),
                    Vehiculo = new VehiculoBE { NroVehiculo = Convert.ToInt32(cmbNroVehiculo.SelectedValue) },
                    TipoVehiculo = txtTipoVehiculo.Text,
                    Motivo = new MotivoBE { IdMotivo = Convert.ToInt32(cmbIdMotivo.SelectedValue) },
                    Multa = new MultaBE { IdMulta = Convert.ToInt32(cmbIdMulta.SelectedValue) }
                };
                new PagoBLL().Registrar(pago);
                MessageBox.Show("Pago registrado correctamente");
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
                var pago = new PagoBE
                {
                    NroPago = Convert.ToInt32(txtNroPago.Text),
                    Vehiculo = new VehiculoBE { NroVehiculo = Convert.ToInt32(cmbNroVehiculo.SelectedValue) },
                    TipoVehiculo = txtTipoVehiculo.Text,
                    Motivo = new MotivoBE { IdMotivo = Convert.ToInt32(cmbIdMotivo.SelectedValue) },
                    Multa = new MultaBE { IdMulta = Convert.ToInt32(cmbIdMulta.SelectedValue) }
                };
                new PagoBLL().Registrar(pago);
                MessageBox.Show("Pago registrado correctamente");
                CargarGrilla();
            }
            catch (Exception ep)
            {
                MessageBox.Show("Error" + ep);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var id = Convert.ToInt32(txtNroPago.Text);
            var confirm = MessageBox.Show("Desea eliminar el pago?", "Confirmar", MessageBoxButtons.YesNo);
            if(confirm == DialogResult.Yes)
            {
                new PagoBLL().Eliminar(id);
                MessageBox.Show("Pago eliminado correctamente");
                CargarGrilla();
            }
        }

        private void FrmPago_Load(object sender, EventArgs e)
        {
            CargarGrilla();
            CargarCombos();
        }
    }
}
