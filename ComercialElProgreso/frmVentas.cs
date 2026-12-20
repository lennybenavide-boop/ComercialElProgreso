using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ComercialElProgreso
{
    public partial class frmVentas : Form
    {
        DataTable carrito;

        public frmVentas()
        {
            InitializeComponent();

            carrito = new DataTable();
            carrito.Columns.Add("IdProducto", typeof(int));
            carrito.Columns.Add("Producto", typeof(string));
            carrito.Columns.Add("PrecioUnitario", typeof(decimal));
            carrito.Columns.Add("Cantidad", typeof(int));
            carrito.Columns.Add("Subtotal", typeof(decimal));
            dgvCarrito.DataSource = carrito;
        }

        private void frmVentas_Load(object sender, EventArgs e)
        {
            try { CargarCombos(); }
            catch (Exception ex) { MessageBox.Show("Error al cargar: " + ex.Message); }
        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e) { MostrarDatosProducto(); }
        private void btnAgregar_Click(object sender, EventArgs e) { Agregar(); }
        private void btnQuitar_Click(object sender, EventArgs e) { Quitar(); }
        private void btnGuardarVenta_Click(object sender, EventArgs e) { GuardarVenta(); }
        private void btnNueva_Click(object sender, EventArgs e) { Nueva(); }

        void CargarCombos()
        {
            cboCliente.DataSource = Conexion.Consultar("SELECT IdCliente, NombreCliente FROM Clientes ORDER BY NombreCliente");
            cboCliente.DisplayMember = "NombreCliente";
            cboCliente.ValueMember = "IdCliente";
            CargarProductos();
        }

        void CargarProductos()
        {
            cboProducto.DataSource = Conexion.Consultar(
                "SELECT IdProducto, NombreProducto, Precio, Stock FROM Productos WHERE Stock > 0 ORDER BY NombreProducto");
            cboProducto.DisplayMember = "NombreProducto";
            cboProducto.ValueMember = "IdProducto";
            MostrarDatosProducto();
        }

        void MostrarDatosProducto()
        {
            var f = cboProducto.SelectedItem as DataRowView;
            if (f == null) { txtPrecio.Text = ""; txtStock.Text = ""; return; }
            txtPrecio.Text = ((decimal)f["Precio"]).ToString("N2");
            txtStock.Text = f["Stock"].ToString();
        }

        void Agregar()
        {
            var f = cboProducto.SelectedItem as DataRowView;
            if (f == null) { MessageBox.Show("Seleccione un producto."); return; }

            int id = (int)f["IdProducto"];
            decimal precio = (decimal)f["Precio"];
            int stock = (int)f["Stock"];
            int cant = (int)nudCantidad.Value;

            DataRow existente = null;
            int yaEnCarrito = 0;
            foreach (DataRow r in carrito.Rows)
                if ((int)r["IdProducto"] == id) { existente = r; yaEnCarrito = (int)r["Cantidad"]; }

            if (cant + yaEnCarrito > stock)
            {
                MessageBox.Show("No hay existencias suficientes. Disponible: " + stock + " (ya en carrito: " + yaEnCarrito + ").");
                return;
            }

            if (existente != null)
            {
                existente["Cantidad"] = yaEnCarrito + cant;
                existente["Subtotal"] = precio * (yaEnCarrito + cant);
            }
            else
            {
                carrito.Rows.Add(id, f["NombreProducto"].ToString(), precio, cant, precio * cant);
            }
            nudCantidad.Value = 1;
            RecalcularTotal();
        }

        void Quitar()
        {
            if (dgvCarrito.CurrentRow == null) return;
            carrito.Rows.RemoveAt(dgvCarrito.CurrentRow.Index);
            RecalcularTotal();
        }

        decimal RecalcularTotal()
        {
            decimal total = 0;
            foreach (DataRow r in carrito.Rows) total += (decimal)r["Subtotal"];
            lblTotal.Text = "Total: $" + total.ToString("N2");
            return total;
        }

        void Nueva()
        {
            carrito.Clear();
            RecalcularTotal();
            nudCantidad.Value = 1;
            CargarProductos();
        }

        void GuardarVenta()
        {
            if (cboCliente.SelectedValue == null) { MessageBox.Show("Seleccione un cliente."); return; }
            if (carrito.Rows.Count == 0) { MessageBox.Show("El carrito está vacío."); return; }

            decimal total = RecalcularTotal();
            try
            {
                int idVenta;
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        try
                        {
                            var cmdV = new SqlCommand(
                                @"INSERT INTO Ventas (FechaVenta, IdCliente, Total) VALUES (GETDATE(), @c, @t);
                                  SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx);
                            cmdV.Parameters.AddWithValue("@c", cboCliente.SelectedValue);
                            cmdV.Parameters.AddWithValue("@t", total);
                            idVenta = (int)cmdV.ExecuteScalar();

                            foreach (DataRow r in carrito.Rows)
                            {
                                var cmdD = new SqlCommand(
                                    @"INSERT INTO Detalle_Venta (IdVenta, IdProducto, Cantidad, PrecioUnitario, Subtotal)
                                      VALUES (@v, @p, @cant, @pu, @sub)", cn, tx);
                                cmdD.Parameters.AddWithValue("@v", idVenta);
                                cmdD.Parameters.AddWithValue("@p", r["IdProducto"]);
                                cmdD.Parameters.AddWithValue("@cant", r["Cantidad"]);
                                cmdD.Parameters.AddWithValue("@pu", r["PrecioUnitario"]);
                                cmdD.Parameters.AddWithValue("@sub", r["Subtotal"]);
                                cmdD.ExecuteNonQuery();

                                var cmdS = new SqlCommand(
                                    "UPDATE Productos SET Stock = Stock - @cant WHERE IdProducto = @p AND Stock >= @cant", cn, tx);
                                cmdS.Parameters.AddWithValue("@cant", r["Cantidad"]);
                                cmdS.Parameters.AddWithValue("@p", r["IdProducto"]);
                                if (cmdS.ExecuteNonQuery() == 0)
                                    throw new Exception("Existencias insuficientes para: " + r["Producto"]);
                            }
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
                MessageBox.Show("Venta #" + idVenta + " registrada. Total: $" + total.ToString("N2"));
                Nueva();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar la venta: " + ex.Message);
                CargarProductos();
            }
        }
    }
}
