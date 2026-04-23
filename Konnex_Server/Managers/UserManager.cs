using System;
using Microsoft.Data.SqlClient; // thu vien moi duoc cai 
using Konnex_Server.Database;

namespace Konnex_Server.Managers
{
    public class UserManager
    {
        private Db_Konnex_App db = new Db_Konnex_App();

        public int Login(string username, string password)
        {
            // Không cần ép kiểu phức tạp, để var tự nhận diện
            using (var conn = db.GetConnection())
            {
                conn.Open(); // Lỗi dừng ở đây sẽ hết nếu Db_Konnex_App cũng dùng thư viện mới

                string query = "SELECT Id FROM Users WHERE Username=@user AND Password=@pass";

                // Dùng SqlCommand trực tiếp, không cần viết tên dài dòng
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    object result = cmd.ExecuteScalar();
                    return (result != null) ? Convert.ToInt32(result) : -1;
                }
            }
        }

        public bool Register(string username, string password)
        {
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Users (Username, Password) VALUES (@user, @pass)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }
    }
}