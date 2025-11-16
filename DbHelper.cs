using System.Configuration;
using System.Data.SqlClient;

namespace InventarioApp
{
    internal static class DbHelper
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["InventarioDB"].ConnectionString;
        }

        public static SqlConnection GetOpenConnection()
        {
            var conn = new SqlConnection(GetConnectionString());
            conn.Open();
            return conn;
        }
    }
}