using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ComercialElProgreso
{
    public partial class frmReportes : Form
    {
        public frmReportes()
        {
            InitializeComponent();
            cboReporte.SelectedIndex = 0;
        }

        private void btnGenerar_Click(object sender, EventArgs e) { Generar(); }

        void Generar()
        {
            try
            {
                string sql = "";
                switch (cboReporte.SelectedIndex)
                {
                    case 0:
                        sql = @"SELECT p.IdProducto, p.NombreProducto AS Producto, c.NombreCategoria AS Categoria, p.Precio, p.Stock AS Existencias
                                FROM Productos p INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria ORDER BY p.NombreProducto";
                        dgvReporte.DataSource = Conexion.Consultar(sql);
                        break;
                    case 1:
                        sql = @"SELECT p.IdProducto, p.NombreProducto AS Producto, c.NombreCategoria AS Categoria, p.Stock AS Existencias
                                FROM Productos p INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
                                WHERE p.Stock <= @min ORDER BY p.Stock";
                        dgvReporte.DataSource = Conexion.Consultar(sql, new SqlParameter("@min", (int)nudMinimo.Value));
                        break;
                    case 2:
                        sql = "SELECT IdCliente, NombreCliente AS Nombre, DUI, Telefono, Direccion FROM Clientes ORDER BY NombreCliente";
                        dgvReporte.DataSource = Conexion.Consultar(sql);
                        break;
                    case 3:
                        sql = @"SELECT v.IdVenta, v.FechaVenta AS Fecha, cl.NombreCliente AS Cliente, p.NombreProducto AS Producto,
                                       d.Cantidad, d.PrecioUnitario, d.Subtotal, v.Total AS TotalVenta
                                FROM Ventas v
                                INNER JOIN Clientes cl ON cl.IdCliente = v.IdCliente
                                INNER JOIN Detalle_Venta d ON d.IdVenta = v.IdVenta
                                INNER JOIN Productos p ON p.IdProducto = d.IdProducto
                                ORDER BY v.FechaVenta DESC, v.IdVenta DESC";
                        dgvReporte.DataSource = Conexion.Consultar(sql);
                        break;
                    case 4:
                        sql = "SELECT COUNT(*) AS CantidadVentas, ISNULL(SUM(Total), 0) AS TotalVendido FROM Ventas";
                        dgvReporte.DataSource = Conexion.Consultar(sql);
                        break;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al generar el reporte: " + ex.Message); }
        }
    }
}
