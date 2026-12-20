using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ComercialElProgreso
{
    public partial class frmProductos : Form
    {
        public frmProductos()
        {
            InitializeComponent();
        }

        private void frmProductos_Load(object sender, EventArgs e)
        {
            try { CargarCategorias(); CargarProductos(); }
            catch (Exception ex) { MessageBox.Show("Error al cargar: " + ex.Message); }
        }

        private void btnGuardar_Click(object sender, EventArgs e) { Guardar(); }
        private void btnModificar_Click(object sender, EventArgs e) { Modificar(); }
        private void btnEliminar_Click(object sender, EventArgs e) { Eliminar(); }
        private void btnLimpiar_Click(object sender, EventArgs e) { Limpiar(); }
        private void btnBuscar_Click(object sender, EventArgs e) { CargarProductos(txtBuscar.Text.Trim()); }

        void CargarCategorias()
        {
            cboCategoria.DataSource = Conexion.Consultar("SELECT IdCategoria, NombreCategoria FROM Categorias ORDER BY NombreCategoria");
            cboCategoria.DisplayMember = "NombreCategoria";
            cboCategoria.ValueMember = "IdCategoria";
        }

        void CargarProductos(string filtro = "")
        {
            dgvProductos.DataSource = Conexion.Consultar(
                @"SELECT p.IdProducto, p.NombreProducto AS Nombre, c.NombreCategoria AS Categoria,
                         p.Descripcion, p.Precio, p.Stock AS Existencias
                  FROM Productos p INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
                  WHERE @f = '' OR p.NombreProducto LIKE '%' + @f + '%' OR CAST(p.IdProducto AS VARCHAR(10)) = @f
                  ORDER BY p.IdProducto",
                new SqlParameter("@f", filtro));
        }

        void Limpiar()
        {
            txtIdProducto.Clear(); txtNombre.Clear(); txtDescripcion.Clear();
            txtPrecio.Clear(); txtStock.Clear(); txtBuscar.Clear();
            if (cboCategoria.Items.Count > 0) cboCategoria.SelectedIndex = 0;
            CargarProductos();
            txtNombre.Focus();
        }

        bool Validar(out decimal precio, out int stock)
        {
            precio = 0; stock = 0;
            if (txtNombre.Text.Trim() == "") { MessageBox.Show("Ingrese el nombre del producto."); return false; }
            if (cboCategoria.SelectedValue == null) { MessageBox.Show("Seleccione una categoría."); return false; }
            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0) { MessageBox.Show("Precio inválido."); return false; }
            if (!int.TryParse(txtStock.Text, out stock) || stock < 0) { MessageBox.Show("Las existencias deben ser un entero mayor o igual a 0."); return false; }
            return true;
        }

        void Guardar()
        {
            decimal precio; int stock;
            if (!Validar(out precio, out stock)) return;
            try
            {
                Conexion.Ejecutar(
                    @"INSERT INTO Productos (NombreProducto, Descripcion, Precio, Stock, IdCategoria)
                      VALUES (@n, @d, @p, @s, @c)",
                    new SqlParameter("@n", txtNombre.Text.Trim()),
                    new SqlParameter("@d", txtDescripcion.Text.Trim()),
                    new SqlParameter("@p", precio),
                    new SqlParameter("@s", stock),
                    new SqlParameter("@c", cboCategoria.SelectedValue));
                MessageBox.Show("Producto registrado.");
                Limpiar();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) MessageBox.Show("Ya existe un producto con ese nombre.");
                else MessageBox.Show("Error de base de datos: " + ex.Message);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Modificar()
        {
            if (txtIdProducto.Text == "") { MessageBox.Show("Seleccione un producto de la tabla."); return; }
            decimal precio; int stock;
            if (!Validar(out precio, out stock)) return;
            try
            {
                Conexion.Ejecutar(
                    @"UPDATE Productos SET NombreProducto=@n, Descripcion=@d, Precio=@p, Stock=@s, IdCategoria=@c
                      WHERE IdProducto=@id",
                    new SqlParameter("@n", txtNombre.Text.Trim()),
                    new SqlParameter("@d", txtDescripcion.Text.Trim()),
                    new SqlParameter("@p", precio),
                    new SqlParameter("@s", stock),
                    new SqlParameter("@c", cboCategoria.SelectedValue),
                    new SqlParameter("@id", int.Parse(txtIdProducto.Text)));
                MessageBox.Show("Producto actualizado.");
                Limpiar();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) MessageBox.Show("Ya existe un producto con ese nombre.");
                else MessageBox.Show("Error de base de datos: " + ex.Message);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void Eliminar()
        {
            if (txtIdProducto.Text == "") { MessageBox.Show("Seleccione un producto de la tabla."); return; }
            if (MessageBox.Show("¿Eliminar el producto seleccionado?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                Conexion.Ejecutar("DELETE FROM Productos WHERE IdProducto=@id",
                    new SqlParameter("@id", int.Parse(txtIdProducto.Text)));
                MessageBox.Show("Producto eliminado.");
                Limpiar();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) MessageBox.Show("No se puede eliminar: el producto tiene ventas asociadas.");
                else MessageBox.Show("Error de base de datos: " + ex.Message);
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var f = dgvProductos.Rows[e.RowIndex];
            txtIdProducto.Text = f.Cells["IdProducto"].Value.ToString();
            txtNombre.Text = f.Cells["Nombre"].Value.ToString();
            txtDescripcion.Text = f.Cells["Descripcion"].Value.ToString();
            txtPrecio.Text = f.Cells["Precio"].Value.ToString();
            txtStock.Text = f.Cells["Existencias"].Value.ToString();
            cboCategoria.SelectedIndex = cboCategoria.FindStringExact(f.Cells["Categoria"].Value.ToString());
        }
    }
}
