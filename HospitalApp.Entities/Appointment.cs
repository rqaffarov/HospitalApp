using System;

namespace HospitalApp.Entities
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public decimal Fee { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }

        // JOIN sorğusundan gələn əlavə sütunlar
        public string PatientName { get; set; }
        public string PatientFin { get; set; }
        public string DoctorName { get; set; }
        public string DepartmentName { get; set; }
    }
}