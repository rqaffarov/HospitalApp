using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using HospitalApp.DataAccess;
using HospitalApp.Entities;

namespace HospitalApp.Business
{
    public class AppointmentService
    {
        private AppointmentRepository _appointmentRepo = new AppointmentRepository();
        private DoctorRepository _doctorRepo = new DoctorRepository();

        public static List<string> GetTimeSlots()
        {
            return new List<string>
            {
                "09:00", "09:30", "10:00", "10:30",
                "11:00", "11:30", "12:00", "13:30",
                "14:00", "14:30", "15:00", "15:30",
                "16:00", "16:30", "17:00"
            };
        }

        public List<Appointment> GetAll(string statusFilter, DateTime? dateFilter)
        {
            return _appointmentRepo.GetAll(statusFilter, dateFilter);
        }

        public DashboardStats GetDashboardStats()
        {
            return _appointmentRepo.GetDashboardStats();
        }

        public void Create(Appointment a)
        {
            if (a.PatientId <= 0)
                throw new Exception("Pasiyent seçilməlidir!");

            if (a.DoctorId <= 0)
                throw new Exception("Həkim seçilməlidir!");

            if (a.AppointmentDate.Date < DateTime.Today)
                throw new Exception("Keçmiş tarixə yeni qəbul yazmaq olmaz!");

            if (string.IsNullOrWhiteSpace(a.AppointmentTime))
                throw new Exception("Qəbul saatını seçin!");

            Doctor doctor = _doctorRepo.GetById(a.DoctorId);
            if (doctor == null)
                throw new Exception("Seçilmiş həkim tapılmadı!");

            if (_appointmentRepo.IsSlotTaken(a.DoctorId, a.AppointmentDate, a.AppointmentTime, 0))
                throw new Exception("Bu həkimin seçilmiş tarix və saatda artıq aktiv qəbulu var!");

            // Biznes qaydası: Qəbul anındakı qiymət tarixçə kimi saxlanılır
            a.Fee = doctor.Fee;
            a.Status = "Gözləmədə";

            try
            {
                _appointmentRepo.Add(a);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    throw new Exception("Bu həkimin seçilmiş vaxtı artıq doludur!");
                throw;
            }
        }

        public void UpdateStatus(int appointmentId, string newStatus)
        {
            if (appointmentId <= 0)
                throw new Exception("Əvvəlcə cədvəldən qəbul seçin!");

            if (newStatus != "Gözləmədə" && newStatus != "Tamamlandı" && newStatus != "Ləğv edildi")
                throw new Exception("Yanlış status dəyəri!");

            try
            {
                _appointmentRepo.UpdateStatus(appointmentId, newStatus);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    throw new Exception("Bu vaxt artıq başqa aktiv qəbul tərəfindən tutulub, ləğv edilmiş qəbulu bərpa etmək olmaz!");
                throw;
            }
        }

        public void Delete(int appointmentId)
        {
            if (appointmentId <= 0)
                throw new Exception("Silmək üçün cədvəldən qəbul seçin!");

            _appointmentRepo.Delete(appointmentId);
        }
    }
}