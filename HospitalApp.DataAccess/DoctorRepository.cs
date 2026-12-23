using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HospitalApp.Entities;

namespace HospitalApp.DataAccess
{
    public class DoctorRepository
    {
        public List<Doctor> GetAll()
        {
            List<Doctor> list = new List<Doctor>();
            string sql = @"SELECT d.DoctorId, d.FullName, d.Phone, d.Fee, d.Experience,
                                  d.DepartmentId, dep.Name AS DepartmentName
                           FROM Doctors d
                           INNER JOIN Departments dep ON d.DepartmentId = dep.DepartmentId
                           ORDER BY d.FullName";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        Doctor d = new Doctor();
                        d.DoctorId = Convert.ToInt32(r["DoctorId"]);
                        d.FullName = r["FullName"].ToString();
                        d.Phone = r["Phone"] == DBNull.Value ? "" : r["Phone"].ToString();
                        d.Fee = Convert.ToDecimal(r["Fee"]);
                        d.Experience = Convert.ToInt32(r["Experience"]);
                        d.DepartmentId = Convert.ToInt32(r["DepartmentId"]);
                        d.DepartmentName = r["DepartmentName"].ToString();
                        list.Add(d);
                    }
                }
            }
            return list;
        }

        public Doctor GetById(int doctorId)
        {
            string sql = @"SELECT d.DoctorId, d.FullName, d.Phone, d.Fee, d.Experience,
                                  d.DepartmentId, dep.Name AS DepartmentName
                           FROM Doctors d
                           INNER JOIN Departments dep ON d.DepartmentId = dep.DepartmentId
                           WHERE d.DoctorId = @id";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = doctorId;
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        Doctor d = new Doctor();
                        d.DoctorId = Convert.ToInt32(r["DoctorId"]);
                        d.FullName = r["FullName"].ToString();
                        d.Phone = r["Phone"] == DBNull.Value ? "" : r["Phone"].ToString();
                        d.Fee = Convert.ToDecimal(r["Fee"]);
                        d.Experience = Convert.ToInt32(r["Experience"]);
                        d.DepartmentId = Convert.ToInt32(r["DepartmentId"]);
                        d.DepartmentName = r["DepartmentName"].ToString();
                        return d;
                    }
                }
            }
            return null;
        }

        public void Add(Doctor d)
        {
            string sql = @"INSERT INTO Doctors (FullName, Phone, Fee, Experience, DepartmentId)
                           VALUES (@fullName, @phone, @fee, @experience, @departmentId)";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@fullName", SqlDbType.NVarChar, 100).Value = d.FullName;
                cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 25).Value =
                    string.IsNullOrWhiteSpace(d.Phone) ? (object)DBNull.Value : d.Phone.Trim();
                cmd.Parameters.Add("@fee", SqlDbType.Decimal).Value = d.Fee;
                cmd.Parameters.Add("@experience", SqlDbType.Int).Value = d.Experience;
                cmd.Parameters.Add("@departmentId", SqlDbType.Int).Value = d.DepartmentId;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Doctor d)
        {
            string sql = @"UPDATE Doctors
                           SET FullName = @fullName, Phone = @phone, Fee = @fee,
                               Experience = @experience, DepartmentId = @departmentId
                           WHERE DoctorId = @id";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = d.DoctorId;
                cmd.Parameters.Add("@fullName", SqlDbType.NVarChar, 100).Value = d.FullName;
                cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 25).Value =
                    string.IsNullOrWhiteSpace(d.Phone) ? (object)DBNull.Value : d.Phone.Trim();
                cmd.Parameters.Add("@fee", SqlDbType.Decimal).Value = d.Fee;
                cmd.Parameters.Add("@experience", SqlDbType.Int).Value = d.Experience;
                cmd.Parameters.Add("@departmentId", SqlDbType.Int).Value = d.DepartmentId;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int doctorId)
        {
            string sql = "DELETE FROM Doctors WHERE DoctorId = @id";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = doctorId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}