namespace SistemasMultas
{
    partial class FrmPago
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtNroPago = new System.Windows.Forms.TextBox();
            this.cmbNroVehiculo = new System.Windows.Forms.ComboBox();
            this.txtTipoVehiculo = new System.Windows.Forms.TextBox();
            this.cmbIdMotivo = new System.Windows.Forms.ComboBox();
            this.cmbIdMulta = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNroPago
            // 
            this.txtNroPago.Location = new System.Drawing.Point(33, 17);
            this.txtNroPago.Name = "txtNroPago";
            this.txtNroPago.Size = new System.Drawing.Size(100, 20);
            this.txtNroPago.TabIndex = 0;
            // 
            // cmbNroVehiculo
            // 
            this.cmbNroVehiculo.FormattingEnabled = true;
            this.cmbNroVehiculo.Location = new System.Drawing.Point(33, 62);
            this.cmbNroVehiculo.Name = "cmbNroVehiculo";
            this.cmbNroVehiculo.Size = new System.Drawing.Size(121, 21);
            this.cmbNroVehiculo.TabIndex = 1;
            // 
            // txtTipoVehiculo
            // 
            this.txtTipoVehiculo.Location = new System.Drawing.Point(33, 113);
            this.txtTipoVehiculo.Name = "txtTipoVehiculo";
            this.txtTipoVehiculo.Size = new System.Drawing.Size(100, 20);
            this.txtTipoVehiculo.TabIndex = 2;
            // 
            // cmbIdMotivo
            // 
            this.cmbIdMotivo.FormattingEnabled = true;
            this.cmbIdMotivo.Location = new System.Drawing.Point(33, 166);
            this.cmbIdMotivo.Name = "cmbIdMotivo";
            this.cmbIdMotivo.Size = new System.Drawing.Size(121, 21);
            this.cmbIdMotivo.TabIndex = 3;
            // 
            // cmbIdMulta
            // 
            this.cmbIdMulta.FormattingEnabled = true;
            this.cmbIdMulta.Location = new System.Drawing.Point(33, 216);
            this.cmbIdMulta.Name = "cmbIdMulta";
            this.cmbIdMulta.Size = new System.Drawing.Size(121, 21);
            this.cmbIdMulta.TabIndex = 4;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(211, 32);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 5;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(211, 78);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(75, 23);
            this.btnModificar.TabIndex = 6;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(211, 132);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnEliminar.TabIndex = 7;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 282);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(785, 197);
            this.dataGridView1.TabIndex = 8;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // FrmPago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.cmbIdMulta);
            this.Controls.Add(this.cmbIdMotivo);
            this.Controls.Add(this.txtTipoVehiculo);
            this.Controls.Add(this.cmbNroVehiculo);
            this.Controls.Add(this.txtNroPago);
            this.Name = "FrmPago";
            this.Text = "FrmPago";
            this.Load += new System.EventHandler(this.FrmPago_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNroPago;
        private System.Windows.Forms.ComboBox cmbNroVehiculo;
        private System.Windows.Forms.TextBox txtTipoVehiculo;
        private System.Windows.Forms.ComboBox cmbIdMotivo;
        private System.Windows.Forms.ComboBox cmbIdMulta;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}