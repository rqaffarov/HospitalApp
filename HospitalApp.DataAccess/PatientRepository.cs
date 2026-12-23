using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HospitalApp.Entities;

namespace HospitalApp.DataAccess
{
    public class PatientRepository
    {
        public List<Patient> GetAll()
        {
            return Search("");
        }

        public List<Patient> Search(string keyword)
        {
            List<Patient> list = new List<Patient>();
            string sql = @"SELECT PatientId, FinCode, FullName, Phone, BirthDate, Gender, Address, CreatedAt
                           FROM Patients
                           WHERE (@kw = N'' OR FullName LIKE @pattern OR FinCode LIKE @pattern OR Phone LIKE @pattern)
                           ORDER BY PatientId DESC";

            string cleanKw = keyword == null ? "" : keyword.Trim();

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@kw", SqlDbType.NVarChar, 100).Value = cleanKw;
                cmd.Parameters.Add("@pattern", SqlDbType.NVarChar, 110).Value = "%" + cleanKw + "%";

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        Patient p = new Patient();
                        p.PatientId = Convert.ToInt32(r["PatientId"]);
                        p.FinCode = r["FinCode"].ToString().Trim();
                        p.FullName = r["FullName"].ToString();
                        p.Phone = r["Phone"].ToString();
                        p.BirthDate = Convert.ToDateTime(r["BirthDate"]);
                        p.Gender = r["Gender"].ToString();
                        p.Address = r["Address"] == DBNull.Value ? "" : r["Address"].ToString();
                        p.CreatedAt = Convert.ToDateTime(r["CreatedAt"]);
                        list.Add(p);
                    }
                }
            }
            return list;
        }

        public bool FinCodeExists(string finCode, int excludePatientId)
        {
            string sql = @"SELECT COUNT(*) FROM Patients
                           WHERE FinCode = @fin AND PatientId <> @excludeId";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@fin", SqlDbType.Char, 7).Value = finCode;
                cmd.Parameters.Add("@excludeId", SqlDbType.Int).Value = excludePatientId;

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void Add(Patient p)
        {
            string sql = @"INSERT INTO Patients (FinCode, FullName, Phone, BirthDate, Gender, Address)
                           VALUES (@fin, @fullName, @phone, @birthDate, @gender, @address)";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@fin", SqlDbType.Char, 7).Value = p.FinCode;
                cmd.Parameters.Add("@fullName", SqlDbType.NVarChar, 100).Value = p.FullName;
                cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 25).Value = p.Phone;
                cmd.Parameters.Add("@birthDate", SqlDbType.Date).Value = p.BirthDate.Date;
                cmd.Parameters.Add("@gender", SqlDbType.NVarChar, 10).Value = p.Gender;
                cmd.Parameters.Add("@address", SqlDbType.NVarChar, 150).Value =
                    string.IsNullOrWhiteSpace(p.Address) ? (object)DBNull.Value : p.Address.Trim();

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Patient p)
        {
            string sql = @"UPDATE Patients
                           SET FinCode = @fin, FullName = @fullName, Phone = @phone,
                               BirthDate = @birthDate, Gender = @gender, Address = @address
                           WHERE PatientId = @id";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = p.PatientId;
                cmd.Parameters.Add("@fin", SqlDbType.Char, 7).Value = p.FinCode;
                cmd.Parameters.Add("@fullName", SqlDbType.NVarChar, 100).Value = p.FullName;
                cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 25).Value = p.Phone;
                cmd.Parameters.Add("@birthDate", SqlDbType.Date).Value = p.BirthDate.Date;
                cmd.Parameters.Add("@gender", SqlDbType.NVarChar, 10).Value = p.Gender;
                cmd.Parameters.Add("@address", SqlDbType.NVarChar, 150).Value =
                    string.IsNullOrWhiteSpace(p.Address) ? (object)DBNull.Value : p.Address.Trim();

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int patientId)
        {
            string sql = "DELETE FROM Patients WHERE PatientId = @id";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = patientId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}