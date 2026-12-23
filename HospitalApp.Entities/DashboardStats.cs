namespace HospitalApp.Entities
{
    public class DashboardStats
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TodayAppointments { get; set; }
        public decimal CompletedRevenue { get; set; }
    }
}