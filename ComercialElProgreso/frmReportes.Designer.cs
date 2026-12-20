namespace ComercialElProgreso
{
    partial class frmReportes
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
            this.lblReporte = new System.Windows.Forms.Label();
            this.cboReporte = new System.Windows.Forms.ComboBox();
            this.lblMinimo = new System.Windows.Forms.Label();
            this.nudMinimo = new System.Windows.Forms.NumericUpDown();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.dgvReporte = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).BeginInit();
            this.SuspendLayout();

            this.lblReporte.AutoSize = true;
            this.lblReporte.Location = new System.Drawing.Point(20, 23);
            this.lblReporte.Size = new System.Drawing.Size(51, 15);
            this.lblReporte.Text = "Reporte:";
            this.lblReporte.Name = "lblReporte";
            this.lblReporte.TabIndex = 0;

            this.cboReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReporte.FormattingEnabled = true;
            this.cboReporte.Items.AddRange(new object[] {
            "Listado general de productos",
            "Productos con existencias bajas",
            "Listado de clientes",
            "Historial de ventas",
            "Total de ventas realizadas"});
            this.cboReporte.Location = new System.Drawing.Point(90, 20);
            this.cboReporte.Size = new System.Drawing.Size(300, 23);
            this.cboReporte.Name = "cboReporte";
            this.cboReporte.TabIndex = 1;

            this.lblMinimo.AutoSize = true;
            this.lblMinimo.Location = new System.Drawing.Point(420, 23);
            this.lblMinimo.Size = new System.Drawing.Size(124, 15);
            this.lblMinimo.Text = "Existencias bajas (≤):";
            this.lblMinimo.Name = "lblMinimo";
            this.lblMinimo.TabIndex = 2;

            this.nudMinimo.Location = new System.Drawing.Point(560, 20);
            this.nudMinimo.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.nudMinimo.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.nudMinimo.Size = new System.Drawing.Size(60, 23);
            this.nudMinimo.Value = new decimal(new int[] {5, 0, 0, 0});
            this.nudMinimo.Name = "nudMinimo";
            this.nudMinimo.TabIndex = 3;

            this.btnGenerar.Location = new System.Drawing.Point(650, 16);
            this.btnGenerar.Size = new System.Drawing.Size(120, 32);
            this.btnGenerar.Text = "Generar";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.TabIndex = 4;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);

            this.dgvReporte.AllowUserToAddRows = false;
            this.dgvReporte.AllowUserToDeleteRows = false;
            this.dgvReporte.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReporte.BackgroundColor = System.Drawing.Color.White;
            this.dgvReporte.Location = new System.Drawing.Point(20, 65);
            this.dgvReporte.MultiSelect = false;
            this.dgvReporte.ReadOnly = true;
            this.dgvReporte.RowHeadersVisible = false;
            this.dgvReporte.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReporte.Size = new System.Drawing.Size(860, 415);
            this.dgvReporte.Name = "dgvReporte";
            this.dgvReporte.TabIndex = 5;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.lblReporte);
            this.Controls.Add(this.cboReporte);
            this.Controls.Add(this.lblMinimo);
            this.Controls.Add(this.nudMinimo);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.dgvReporte);
            this.Name = "frmReportes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Consultas y reportes";
            ((System.ComponentModel.ISupportInitialize)(this.nudMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblReporte;
        private System.Windows.Forms.ComboBox cboReporte;
        private System.Windows.Forms.Label lblMinimo;
        private System.Windows.Forms.NumericUpDown nudMinimo;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.DataGridView dgvReporte;
    }
}
