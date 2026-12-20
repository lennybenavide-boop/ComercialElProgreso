namespace ComercialElProgreso
{
    partial class frmVentas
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
            this.lblCliente = new System.Windows.Forms.Label();
            this.cboCliente = new System.Windows.Forms.ComboBox();
            this.lblProducto = new System.Windows.Forms.Label();
            this.cboProducto = new System.Windows.Forms.ComboBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.dgvCarrito = new System.Windows.Forms.DataGridView();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnGuardarVenta = new System.Windows.Forms.Button();
            this.btnNueva = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarrito)).BeginInit();
            this.SuspendLayout();

            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(20, 23);
            this.lblCliente.Size = new System.Drawing.Size(47, 15);
            this.lblCliente.Text = "Cliente:";
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.TabIndex = 0;

            this.cboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCliente.FormattingEnabled = true;
            this.cboCliente.Location = new System.Drawing.Point(100, 20);
            this.cboCliente.Size = new System.Drawing.Size(320, 23);
            this.cboCliente.Name = "cboCliente";
            this.cboCliente.TabIndex = 1;

            this.lblProducto.AutoSize = true;
            this.lblProducto.Location = new System.Drawing.Point(20, 63);
            this.lblProducto.Size = new System.Drawing.Size(55, 15);
            this.lblProducto.Text = "Producto:";
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.TabIndex = 2;

            this.cboProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProducto.FormattingEnabled = true;
            this.cboProducto.Location = new System.Drawing.Point(100, 60);
            this.cboProducto.Size = new System.Drawing.Size(320, 23);
            this.cboProducto.Name = "cboProducto";
            this.cboProducto.TabIndex = 3;
            this.cboProducto.SelectedIndexChanged += new System.EventHandler(this.cboProducto_SelectedIndexChanged);

            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(20, 103);
            this.lblPrecio.Size = new System.Drawing.Size(43, 15);
            this.lblPrecio.Text = "Precio:";
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.TabIndex = 4;

            this.txtPrecio.Location = new System.Drawing.Point(120, 100);
            this.txtPrecio.Size = new System.Drawing.Size(100, 23);
            this.txtPrecio.ReadOnly = true;
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.TabIndex = 5;

            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(250, 103);
            this.lblStock.Size = new System.Drawing.Size(72, 15);
            this.lblStock.Text = "Existencias:";
            this.lblStock.Name = "lblStock";
            this.lblStock.TabIndex = 6;

            this.txtStock.Location = new System.Drawing.Point(350, 100);
            this.txtStock.Size = new System.Drawing.Size(100, 23);
            this.txtStock.ReadOnly = true;
            this.txtStock.Name = "txtStock";
            this.txtStock.TabIndex = 7;

            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(500, 103);
            this.lblCantidad.Size = new System.Drawing.Size(56, 15);
            this.lblCantidad.Text = "Cantidad:";
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.TabIndex = 8;

            this.nudCantidad.Location = new System.Drawing.Point(570, 100);
            this.nudCantidad.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.nudCantidad.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudCantidad.Size = new System.Drawing.Size(80, 23);
            this.nudCantidad.Value = new decimal(new int[] {1, 0, 0, 0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.TabIndex = 9;

            this.btnAgregar.Location = new System.Drawing.Point(690, 96);
            this.btnAgregar.Size = new System.Drawing.Size(150, 32);
            this.btnAgregar.Text = "Agregar al carrito";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.TabIndex = 10;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            this.dgvCarrito.AllowUserToAddRows = false;
            this.dgvCarrito.AllowUserToDeleteRows = false;
            this.dgvCarrito.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCarrito.BackgroundColor = System.Drawing.Color.White;
            this.dgvCarrito.Location = new System.Drawing.Point(20, 145);
            this.dgvCarrito.MultiSelect = false;
            this.dgvCarrito.ReadOnly = true;
            this.dgvCarrito.RowHeadersVisible = false;
            this.dgvCarrito.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCarrito.Size = new System.Drawing.Size(860, 300);
            this.dgvCarrito.Name = "dgvCarrito";
            this.dgvCarrito.TabIndex = 11;

            this.btnQuitar.Location = new System.Drawing.Point(20, 460);
            this.btnQuitar.Size = new System.Drawing.Size(150, 32);
            this.btnQuitar.Text = "Quitar seleccionado";
            this.btnQuitar.UseVisualStyleBackColor = true;
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.TabIndex = 12;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);

            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(300, 462);
            this.lblTotal.Size = new System.Drawing.Size(103, 25);
            this.lblTotal.Text = "Total: $0.00";
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 13;

            this.btnGuardarVenta.Location = new System.Drawing.Point(640, 456);
            this.btnGuardarVenta.Size = new System.Drawing.Size(120, 32);
            this.btnGuardarVenta.Text = "Guardar venta";
            this.btnGuardarVenta.UseVisualStyleBackColor = true;
            this.btnGuardarVenta.Name = "btnGuardarVenta";
            this.btnGuardarVenta.TabIndex = 14;
            this.btnGuardarVenta.Click += new System.EventHandler(this.btnGuardarVenta_Click);

            this.btnNueva.Location = new System.Drawing.Point(770, 456);
            this.btnNueva.Size = new System.Drawing.Size(110, 32);
            this.btnNueva.Text = "Nueva venta";
            this.btnNueva.UseVisualStyleBackColor = true;
            this.btnNueva.Name = "btnNueva";
            this.btnNueva.TabIndex = 15;
            this.btnNueva.Click += new System.EventHandler(this.btnNueva_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.cboCliente);
            this.Controls.Add(this.lblProducto);
            this.Controls.Add(this.cboProducto);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.txtStock);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.nudCantidad);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.dgvCarrito);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnGuardarVenta);
            this.Controls.Add(this.btnNueva);
            this.Name = "frmVentas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registro de ventas";
            this.Load += new System.EventHandler(this.frmVentas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarrito)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.ComboBox cboProducto;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dgvCarrito;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnGuardarVenta;
        private System.Windows.Forms.Button btnNueva;
    }
}
