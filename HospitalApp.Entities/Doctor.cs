namespace HospitalApp.Entities
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public decimal Fee { get; set; }
        public int Experience { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        // Qəbul formundakı ComboBox üçün rahat görünüş
        public string DisplayText
        {
            get { return FullName + " (" + DepartmentName + " - " + Fee.ToString("0.00") + " AZN)"; }
        }
    }
}