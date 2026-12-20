using System.Data;
using System.Data.SqlClient;

namespace ComercialElProgreso
{
    public static class Conexion
    {
        public static string Cadena = @"Data Source=.;Initial Catalog=ComercialDB;Integrated Security=True";

        public static SqlConnection Obtener()
        {
            return new SqlConnection(Cadena);
        }

        public static DataTable Consultar(string sql, params SqlParameter[] ps)
        {
            using (var cn = Obtener())
            using (var da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddRange(ps);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int Ejecutar(string sql, params SqlParameter[] ps)
        {
            using (var cn = Obtener())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(ps);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Escalar(string sql, params SqlParameter[] ps)
        {
            using (var cn = Obtener())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(ps);
                cn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
