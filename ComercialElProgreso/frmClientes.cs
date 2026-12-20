using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ComercialElProgreso
{
    public partial class frmClientes : Form
    {
        public frmClientes()
        {
            InitializeComponent();
        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            try { CargarClientes(); }
            catch (Exception ex) { MessageBox.Show("Error al cargar: " + ex.Message); }
        }

        private void btnGuardar_Click(object sender, EventArgs e) { Guardar(); }
        private void btnModificar_Click(object sender, EventArgs e) { Modificar(); }
        private void btnEliminar_Click(object sender, EventArgs e) { Eliminar(); }
        private void btnLimpiar_Click(object sender, EventArgs e) { Limpiar(); }
        private void btnBuscar_Click(object sender, EventArgs e) { CargarClientes(txtBuscar.Text.Trim()); }

        void CargarClientes(string filtro = "")
        {
            dgvClientes.DataSource = Conexion.Consultar(
                @"SELECT IdCliente, NombreCliente AS Nombre, DUI, Telefono, Direccion
                  FROM Clientes
                  WHERE @f = '' OR NombreCliente LIKE '%' + @f + '%' OR DUI LIKE '%' + @f + '%'
                  ORDER BY IdCliente",
                new SqlParameter("@f", filtro));
        }

        void Limpiar()
        {
            txtIdCliente.Clear(); txtNombre.Clear(); txtDUI.Clear();
            txtTelefono.Clear(); txtDireccion.Clear(); txtBuscar.Clear();
            CargarClientes();
            txtNombre.Focus();
        }

        bool Validar()
        {
            if (txtNombre.Text.Trim() == "") { MessageBox.Show("Ingrese el nombre."); return false; }
            if (txtDUI.Text.Trim() == "") { MessageBox.Show("Ingrese el DUI."); return false; }
            return true;
        }

        void Guardar()
        {
            if (!Validar()) return;
            try
            {
                Conexion.Ejecutar(
                    "INSERT INTO Clientes (NombreCliente, DUI, Telefono, Direccion) VALUES (@n, @d, @t, @dir)",
                    new SqlParameter("@n", txtNombre.Text.Trim()),
                    new SqlParameter("@d", txtDUI.Text.Trim()),
                    new SqlParameter("@t", txtTelefono.Text.Trim()),
                    new SqlParameter("@dir", txtDireccion.Text.Trim()));
                MessageBox.Show("Cliente registrado.");
                Limpiar();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) MessageBox.Show("Ya existe un cliente con ese DUI.");
                else MessageBox.Show("Error de base de datos: " + ex.Message);
            }
        }

        void Modificar()
        {
            if (txtIdCliente.Text == "") { MessageBox.Show("Seleccione un cliente de la tabla."); return; }
            if (!Validar()) return;
            try
            {
                Conexion.Ejecutar(
                    @"UPDATE Clientes SET NombreCliente=@n, DUI=@d, Telefono=@t, Direccion=@dir
                      WHERE IdCliente=@id",
                    new SqlParameter("@n", txtNombre.Text.Trim()),
                    new SqlParameter("@d", txtDUI.Text.Trim()),
                    new SqlParameter("@t", txtTelefono.Text.Trim()),
                    new SqlParameter("@dir", txtDireccion.Text.Trim()),
                    new SqlParameter("@id", int.Parse(txtIdCliente.Text)));
                MessageBox.Show("Cliente actualizado.");
                Limpiar();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) MessageBox.Show("Ya existe un cliente con ese DUI.");
                else MessageBox.Show("Error de base de datos: " + ex.Message);
            }
        }

        void Eliminar()
        {
            if (txtIdCliente.Text == "") { MessageBox.Show("Seleccione un cliente de la tabla."); return; }
            int id = int.Parse(txtIdCliente.Text);
            try
            {
                int ventas = (int)Conexion.Escalar("SELECT COUNT(*) FROM Ventas WHERE IdCliente=@id", new SqlParameter("@id", id));
                if (ventas > 0) { MessageBox.Show("No se puede eliminar: el cliente tiene transacciones asociadas."); return; }
                if (MessageBox.Show("¿Eliminar el cliente seleccionado?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                Conexion.Ejecutar("DELETE FROM Clientes WHERE IdCliente=@id", new SqlParameter("@id", id));
                MessageBox.Show("Cliente eliminado.");
                Limpiar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var f = dgvClientes.Rows[e.RowIndex];
            txtIdCliente.Text = f.Cells["IdCliente"].Value.ToString();
            txtNombre.Text = f.Cells["Nombre"].Value.ToString();
            txtDUI.Text = f.Cells["DUI"].Value.ToString();
            txtTelefono.Text = f.Cells["Telefono"].Value.ToString();
            txtDireccion.Text = f.Cells["Direccion"].Value.ToString();
        }
    }
}
