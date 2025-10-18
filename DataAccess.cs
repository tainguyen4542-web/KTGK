using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace KTGK
{
    public static class DataAccess
    {
        private static readonly string _cnn =
            ConfigurationManager.ConnectionStrings["QLTinhHinh"].ConnectionString;

        public static DataTable Query(string sql, params SqlParameter[] ps)
        {
            using (var con = new SqlConnection(_cnn))
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                var tb = new DataTable();
                con.Open();
                da.Fill(tb);
                return tb;
            }
        }

        public static int Execute(string sql, params SqlParameter[] ps)
        {
            using (var con = new SqlConnection(_cnn))
            using (var cmd = new SqlCommand(sql, con))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params SqlParameter[] ps)
        {
            using (var con = new SqlConnection(_cnn))
            using (var cmd = new SqlCommand(sql, con))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
