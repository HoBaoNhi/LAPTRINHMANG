using System;
using Microsoft.Data.SqlClient;
using Konnex_Server.Database;

namespace Konnex_Server.Managers
{
    public class UserManager
    {
        Db_Konnex_App db = new Db_Konnex_App();

        public int Login(string username, string password)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                string sql = "SELECT Id FROM Users WHERE Username=@u AND Password=@p";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                var result = cmd.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }

        public bool Register(string username, string password)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO Users (Username, Password) VALUES (@u, @p)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}