using System;
using System.Data;
using System.Data.SqlClient;
using HospitalApp.Entities;

namespace HospitalApp.DataAccess
{
    public class UserRepository
    {
        public User Login(string username, string password)
        {
            string sql = @"SELECT UserId, Username, FullName, Role
                           FROM Users
                           WHERE Username = @username AND Password = @password";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@password", SqlDbType.NVarChar, 100).Value = password;

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        User u = new User();
                        u.UserId = Convert.ToInt32(r["UserId"]);
                        u.Username = r["Username"].ToString();
                        u.FullName = r["FullName"].ToString();
                        u.Role = r["Role"].ToString();
                        return u;
                    }
                }
            }
            return null;
        }
    }
}