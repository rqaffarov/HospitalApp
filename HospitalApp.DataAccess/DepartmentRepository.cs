using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HospitalApp.Entities;

namespace HospitalApp.DataAccess
{
    public class DepartmentRepository
    {
        public List<Department> GetAll()
        {
            List<Department> list = new List<Department>();
            string sql = "SELECT DepartmentId, Name FROM Departments ORDER BY Name";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        Department dep = new Department();
                        dep.DepartmentId = Convert.ToInt32(r["DepartmentId"]);
                        dep.Name = r["Name"].ToString();
                        list.Add(dep);
                    }
                }
            }
            return list;
        }

        public void Add(Department dep)
        {
            string sql = "INSERT INTO Departments (Name) VALUES (@name)";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 60).Value = dep.Name;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}