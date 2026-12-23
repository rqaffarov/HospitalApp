using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HospitalApp.Entities;

namespace HospitalApp.DataAccess
{
    public class AppointmentRepository
    {
        public List<Appointment> GetAll(string statusFilter, DateTime? dateFilter)
        {
            List<Appointment> list = new List<Appointment>();
            string sql = @"SELECT a.AppointmentId, a.PatientId, a.DoctorId, a.AppointmentDate,
                                  a.AppointmentTime, a.Fee, a.Status, a.Notes, a.CreatedAt,
                                  p.FullName AS PatientName, p.FinCode AS PatientFin,
                                  d.FullName AS DoctorName, dep.Name AS DepartmentName
                           FROM Appointments a
                           INNER JOIN Patients p ON a.PatientId = p.PatientId
                           INNER JOIN Doctors d ON a.DoctorId = d.DoctorId
                           INNER JOIN Departments dep ON d.DepartmentId = dep.DepartmentId
                           WHERE (@status IS NULL OR a.Status = @status)
                             AND (@date IS NULL OR a.AppointmentDate = @date)
                           ORDER BY a.AppointmentDate DESC, a.AppointmentTime ASC";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                bool hasStatus = !string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Hamısı";
                cmd.Parameters.Add("@status", SqlDbType.NVarChar, 25).Value =
                    hasStatus ? (object)statusFilter : DBNull.Value;
                cmd.Parameters.Add("@date", SqlDbType.Date).Value =
                    dateFilter.HasValue ? (object)dateFilter.Value.Date : DBNull.Value;

                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        Appointment a = new Appointment();
                        a.AppointmentId = Convert.ToInt32(r["AppointmentId"]);
                        a.PatientId = Convert.ToInt32(r["PatientId"]);
                        a.DoctorId = Convert.ToInt32(r["DoctorId"]);
                        a.AppointmentDate = Convert.ToDateTime(r["AppointmentDate"]);
                        a.AppointmentTime = r["AppointmentTime"].ToString();
                        a.Fee = Convert.ToDecimal(r["Fee"]);
                        a.Status = r["Status"].ToString();
                        a.Notes = r["Notes"] == DBNull.Value ? "" : r["Notes"].ToString();
                        a.CreatedAt = Convert.ToDateTime(r["CreatedAt"]);
                        a.PatientName = r["PatientName"].ToString();
                        a.PatientFin = r["PatientFin"].ToString().Trim();
                        a.DoctorName = r["DoctorName"].ToString();
                        a.DepartmentName = r["DepartmentName"].ToString();
                        list.Add(a);
                    }
                }
            }
            return list;
        }

        public bool IsSlotTaken(int doctorId, DateTime date, string time, int excludeAppointmentId)
        {
            string sql = @"SELECT COUNT(*) FROM Appointments
                           WHERE DoctorId = @doctorId
                             AND AppointmentDate = @date
                             AND AppointmentTime = @time
                             AND Status <> N'Ləğv edildi'
                             AND AppointmentId <> @excludeId";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@doctorId", SqlDbType.Int).Value = doctorId;
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = date.Date;
                cmd.Parameters.Add("@time", SqlDbType.NVarChar, 5).Value = time;
                cmd.Parameters.Add("@excludeId", SqlDbType.Int).Value = excludeAppointmentId;

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void Add(Appointment a)
        {
            string sql = @"INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, AppointmentTime, Fee, Status, Notes)
                           VALUES (@patientId, @doctorId, @date, @time, @fee, @status, @notes)";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@patientId", SqlDbType.Int).Value = a.PatientId;
                cmd.Parameters.Add("@doctorId", SqlDbType.Int).Value = a.DoctorId;
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = a.AppointmentDate.Date;
                cmd.Parameters.Add("@time", SqlDbType.NVarChar, 5).Value = a.AppointmentTime;
                cmd.Parameters.Add("@fee", SqlDbType.Decimal).Value = a.Fee;
                cmd.Parameters.Add("@status", SqlDbType.NVarChar, 25).Value = a.Status;
                cmd.Parameters.Add("@notes", SqlDbType.NVarChar, 250).Value =
                    string.IsNullOrWhiteSpace(a.Notes) ? (object)DBNull.Value : a.Notes.Trim();

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateStatus(int appointmentId, string status)
        {
            string sql = "UPDATE Appointments SET Status = @status WHERE AppointmentId = @id";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = appointmentId;
                cmd.Parameters.Add("@status", SqlDbType.NVarChar, 25).Value = status;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int appointmentId)
        {
            string sql = "DELETE FROM Appointments WHERE AppointmentId = @id";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = appointmentId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DashboardStats GetDashboardStats()
        {
            DashboardStats stats = new DashboardStats();
            string sql = @"SELECT
                (SELECT COUNT(*) FROM Patients) AS TotalPatients,
                (SELECT COUNT(*) FROM Doctors) AS TotalDoctors,
                (SELECT COUNT(*) FROM Appointments
                 WHERE AppointmentDate = CAST(GETDATE() AS DATE) AND Status <> N'Ləğv edildi') AS TodayAppointments,
                (SELECT ISNULL(SUM(Fee), 0) FROM Appointments WHERE Status = N'Tamamlandı') AS CompletedRevenue";

            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        stats.TotalPatients = Convert.ToInt32(r["TotalPatients"]);
                        stats.TotalDoctors = Convert.ToInt32(r["TotalDoctors"]);
                        stats.TodayAppointments = Convert.ToInt32(r["TodayAppointments"]);
                        stats.CompletedRevenue = Convert.ToDecimal(r["CompletedRevenue"]);
                    }
                }
            }
            return stats;
        }
    }
}