using System;

namespace HospitalApp.Entities
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string FinCode { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; }

        // Qəbul formundakı ComboBox üçün rahat görünüş
        public string DisplayText
        {
            get { return FullName + " (" + FinCode + ")"; }
        }
    }
}