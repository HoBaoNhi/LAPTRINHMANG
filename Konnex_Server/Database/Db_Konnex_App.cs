using System;
using Microsoft.Data.SqlClient;
namespace Konnex_Server.Database
{
    public class Db_Konnex_App
    {
        private string connectionString = "Server=LAPTOP-Q373VA1O\\SQLEXPRESS_CNTT;Database=Konnex_App;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection() => new SqlConnection(connectionString);

        // TEST CONNECTION (rất hữu ích)
        public bool TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}