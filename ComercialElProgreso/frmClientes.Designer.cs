namespace ComercialElProgreso
{
    partial class frmClientes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblIdCliente = new System.Windows.Forms.Label();
            this.txtIdCliente = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblDUI = new System.Windows.Forms.Label();
            this.txtDUI = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.SuspendLayout();

            this.lblIdCliente.AutoSize = true;
            this.lblIdCliente.Location = new System.Drawing.Point(20, 23);
            this.lblIdCliente.Size = new System.Drawing.Size(60, 15);
            this.lblIdCliente.Text = "Código:";
            this.lblIdCliente.Name = "lblIdCliente";
            this.lblIdCliente.TabIndex = 0;

            this.txtIdCliente.Location = new System.Drawing.Point(120, 20);
            this.txtIdCliente.Size = new System.Drawing.Size(220, 23);
            this.txtIdCliente.ReadOnly = true;
            this.txtIdCliente.Name = "txtIdCliente";
            this.txtIdCliente.TabIndex = 1;

            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(20, 58);
            this.lblNombre.Size = new System.Drawing.Size(60, 15);
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.TabIndex = 2;

            this.txtNombre.Location = new System.Drawing.Point(120, 55);
            this.txtNombre.Size = new System.Drawing.Size(220, 23);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.TabIndex = 3;

            this.lblDUI.AutoSize = true;
            this.lblDUI.Location = new System.Drawing.Point(20, 93);
            this.lblDUI.Size = new System.Drawing.Size(28, 15);
            this.lblDUI.Text = "DUI:";
            this.lblDUI.Name = "lblDUI";
            this.lblDUI.TabIndex = 4;

            this.txtDUI.Location = new System.Drawing.Point(120, 90);
            this.txtDUI.Size = new System.Drawing.Size(220, 23);
            this.txtDUI.Name = "txtDUI";
            this.txtDUI.TabIndex = 5;

            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(20, 128);
            this.lblTelefono.Size = new System.Drawing.Size(55, 15);
            this.lblTelefono.Text = "Teléfono:";
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.TabIndex = 6;

            this.txtTelefono.Location = new System.Drawing.Point(120, 125);
            this.txtTelefono.Size = new System.Drawing.Size(220, 23);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.TabIndex = 7;

            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Location = new System.Drawing.Point(20, 163);
            this.lblDireccion.Size = new System.Drawing.Size(58, 15);
            this.lblDireccion.Text = "Dirección:";
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.TabIndex = 8;

            this.txtDireccion.Location = new System.Drawing.Point(120, 160);
            this.txtDireccion.Size = new System.Drawing.Size(220, 23);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.TabIndex = 9;

            this.btnGuardar.Location = new System.Drawing.Point(420, 20);
            this.btnGuardar.Size = new System.Drawing.Size(120, 32);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.TabIndex = 10;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnModificar.Location = new System.Drawing.Point(560, 20);
            this.btnModificar.Size = new System.Drawing.Size(120, 32);
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.TabIndex = 11;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);

            this.btnEliminar.Location = new System.Drawing.Point(420, 60);
            this.btnEliminar.Size = new System.Drawing.Size(120, 32);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.TabIndex = 12;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.btnLimpiar.Location = new System.Drawing.Point(560, 60);
            this.btnLimpiar.Size = new System.Drawing.Size(120, 32);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.TabIndex = 13;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(420, 128);
            this.lblBuscar.Size = new System.Drawing.Size(46, 15);
            this.lblBuscar.Text = "Buscar:";
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.TabIndex = 14;

            this.txtBuscar.Location = new System.Drawing.Point(520, 125);
            this.txtBuscar.Size = new System.Drawing.Size(200, 23);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.TabIndex = 15;

            this.btnBuscar.Location = new System.Drawing.Point(740, 121);
            this.btnBuscar.Size = new System.Drawing.Size(120, 32);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.TabIndex = 16;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            this.dgvClientes.AllowUserToAddRows = false;
            this.dgvClientes.AllowUserToDeleteRows = false;
            this.dgvClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.BackgroundColor = System.Drawing.Color.White;
            this.dgvClientes.Location = new System.Drawing.Point(20, 220);
            this.dgvClientes.MultiSelect = false;
            this.dgvClientes.ReadOnly = true;
            this.dgvClientes.RowHeadersVisible = false;
            this.dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.Size = new System.Drawing.Size(860, 280);
            this.dgvClientes.Name = "dgvClientes";
            this.dgvClientes.TabIndex = 17;
            this.dgvClientes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClientes_CellClick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 520);
            this.Controls.Add(this.lblIdCliente);
            this.Controls.Add(this.txtIdCliente);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblDUI);
            this.Controls.Add(this.txtDUI);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.lblDireccion);
            this.Controls.Add(this.txtDireccion);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.dgvClientes);
            this.Name = "frmClientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de clientes";
            this.Load += new System.EventHandler(this.frmClientes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblIdCliente;
        private System.Windows.Forms.TextBox txtIdCliente;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblDUI;
        private System.Windows.Forms.TextBox txtDUI;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvClientes;
    }
}
