namespace ComercialElProgreso
{
    partial class frmProductos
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
            this.lblIdProducto = new System.Windows.Forms.Label();
            this.txtIdProducto = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cboCategoria = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();

            this.lblIdProducto.AutoSize = true;
            this.lblIdProducto.Location = new System.Drawing.Point(20, 23);
            this.lblIdProducto.Size = new System.Drawing.Size(60, 15);
            this.lblIdProducto.Text = "Código:";
            this.lblIdProducto.Name = "lblIdProducto";
            this.lblIdProducto.TabIndex = 0;

            this.txtIdProducto.Location = new System.Drawing.Point(120, 20);
            this.txtIdProducto.Size = new System.Drawing.Size(220, 23);
            this.txtIdProducto.ReadOnly = true;
            this.txtIdProducto.Name = "txtIdProducto";
            this.txtIdProducto.TabIndex = 1;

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

            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(20, 93);
            this.lblDescripcion.Size = new System.Drawing.Size(72, 15);
            this.lblDescripcion.Text = "Descripción:";
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.TabIndex = 4;

            this.txtDescripcion.Location = new System.Drawing.Point(120, 90);
            this.txtDescripcion.Size = new System.Drawing.Size(220, 23);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.TabIndex = 5;

            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(20, 128);
            this.lblPrecio.Size = new System.Drawing.Size(43, 15);
            this.lblPrecio.Text = "Precio:";
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.TabIndex = 6;

            this.txtPrecio.Location = new System.Drawing.Point(120, 125);
            this.txtPrecio.Size = new System.Drawing.Size(220, 23);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.TabIndex = 7;

            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(20, 163);
            this.lblStock.Size = new System.Drawing.Size(72, 15);
            this.lblStock.Text = "Existencias:";
            this.lblStock.Name = "lblStock";
            this.lblStock.TabIndex = 8;

            this.txtStock.Location = new System.Drawing.Point(120, 160);
            this.txtStock.Size = new System.Drawing.Size(220, 23);
            this.txtStock.Name = "txtStock";
            this.txtStock.TabIndex = 9;

            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(20, 198);
            this.lblCategoria.Size = new System.Drawing.Size(59, 15);
            this.lblCategoria.Text = "Categoría:";
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.TabIndex = 10;

            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoria.FormattingEnabled = true;
            this.cboCategoria.Location = new System.Drawing.Point(120, 195);
            this.cboCategoria.Size = new System.Drawing.Size(220, 23);
            this.cboCategoria.Name = "cboCategoria";
            this.cboCategoria.TabIndex = 11;

            this.btnGuardar.Location = new System.Drawing.Point(420, 20);
            this.btnGuardar.Size = new System.Drawing.Size(120, 32);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.TabIndex = 12;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnModificar.Location = new System.Drawing.Point(560, 20);
            this.btnModificar.Size = new System.Drawing.Size(120, 32);
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.TabIndex = 13;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);

            this.btnEliminar.Location = new System.Drawing.Point(420, 60);
            this.btnEliminar.Size = new System.Drawing.Size(120, 32);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.TabIndex = 14;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.btnLimpiar.Location = new System.Drawing.Point(560, 60);
            this.btnLimpiar.Size = new System.Drawing.Size(120, 32);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.TabIndex = 15;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(420, 128);
            this.lblBuscar.Size = new System.Drawing.Size(46, 15);
            this.lblBuscar.Text = "Buscar:";
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.TabIndex = 16;

            this.txtBuscar.Location = new System.Drawing.Point(520, 125);
            this.txtBuscar.Size = new System.Drawing.Size(200, 23);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.TabIndex = 17;

            this.btnBuscar.Location = new System.Drawing.Point(740, 121);
            this.btnBuscar.Size = new System.Drawing.Size(120, 32);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.TabIndex = 18;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            this.dgvProductos.AllowUserToAddRows = false;
            this.dgvProductos.AllowUserToDeleteRows = false;
            this.dgvProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductos.BackgroundColor = System.Drawing.Color.White;
            this.dgvProductos.Location = new System.Drawing.Point(20, 240);
            this.dgvProductos.MultiSelect = false;
            this.dgvProductos.ReadOnly = true;
            this.dgvProductos.RowHeadersVisible = false;
            this.dgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.Size = new System.Drawing.Size(860, 280);
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.TabIndex = 19;
            this.dgvProductos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductos_CellClick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.lblIdProducto);
            this.Controls.Add(this.txtIdProducto);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.txtStock);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.cboCategoria);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.dgvProductos);
            this.Name = "frmProductos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de productos";
            this.Load += new System.EventHandler(this.frmProductos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblIdProducto;
        private System.Windows.Forms.TextBox txtIdProducto;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvProductos;
    }
}
