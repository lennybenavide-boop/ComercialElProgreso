namespace ComercialElProgreso
{
    partial class frmPrincipal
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnProductos = new System.Windows.Forms.Button();
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnVentas = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(20, 20);
            this.lblTitulo.Size = new System.Drawing.Size(320, 30);
            this.lblTitulo.Text = "Comercial El Progreso";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;

            this.btnProductos.Location = new System.Drawing.Point(80, 70);
            this.btnProductos.Size = new System.Drawing.Size(200, 32);
            this.btnProductos.Text = "Productos";
            this.btnProductos.UseVisualStyleBackColor = true;
            this.btnProductos.Name = "btnProductos";
            this.btnProductos.TabIndex = 1;
            this.btnProductos.Click += new System.EventHandler(this.btnProductos_Click);

            this.btnClientes.Location = new System.Drawing.Point(80, 120);
            this.btnClientes.Size = new System.Drawing.Size(200, 32);
            this.btnClientes.Text = "Clientes";
            this.btnClientes.UseVisualStyleBackColor = true;
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.TabIndex = 2;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);

            this.btnVentas.Location = new System.Drawing.Point(80, 170);
            this.btnVentas.Size = new System.Drawing.Size(200, 32);
            this.btnVentas.Text = "Ventas";
            this.btnVentas.UseVisualStyleBackColor = true;
            this.btnVentas.Name = "btnVentas";
            this.btnVentas.TabIndex = 3;
            this.btnVentas.Click += new System.EventHandler(this.btnVentas_Click);

            this.btnReportes.Location = new System.Drawing.Point(80, 220);
            this.btnReportes.Size = new System.Drawing.Size(200, 32);
            this.btnReportes.Text = "Consultas y reportes";
            this.btnReportes.UseVisualStyleBackColor = true;
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.TabIndex = 4;
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);

            this.btnSalir.Location = new System.Drawing.Point(80, 270);
            this.btnSalir.Size = new System.Drawing.Size(200, 32);
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.TabIndex = 5;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 340);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnProductos);
            this.Controls.Add(this.btnClientes);
            this.Controls.Add(this.btnVentas);
            this.Controls.Add(this.btnReportes);
            this.Controls.Add(this.btnSalir);
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Comercial El Progreso";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnProductos;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Button btnVentas;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnSalir;
    }
}
