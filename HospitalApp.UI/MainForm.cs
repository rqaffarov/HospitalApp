using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalApp.Business;
using HospitalApp.Entities;

namespace HospitalApp.UI
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private AppointmentService _appointmentService = new AppointmentService();

        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;

            ApplyStyles();
            WireEvents();
        }

        private void ApplyStyles()
        {
            UiStyle.StyleButton(btnNavDashboard, UiStyle.PrimaryTeal, Color.White);
            UiStyle.StyleButton(btnNavPatients, UiStyle.SidebarDark, Color.FromArgb(203, 213, 225));
            UiStyle.StyleButton(btnNavDoctors, UiStyle.SidebarDark, Color.FromArgb(203, 213, 225));
            UiStyle.StyleButton(btnNavAppointments, UiStyle.SidebarDark, Color.FromArgb(203, 213, 225));
            UiStyle.StyleButton(btnLogout, UiStyle.DangerRed, Color.White);
            UiStyle.StyleButton(btnRefresh, UiStyle.BorderGray, UiStyle.TextDark);
            UiStyle.StyleButton(btnQuickAppointment, UiStyle.PrimaryTeal, Color.White);
            UiStyle.StyleGrid(dgvRecent);

            lblUserName.Text = _currentUser.FullName;
            lblUserRole.Text = _currentUser.Role;
            lblDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
        }

        private void ApplyPermissions()
        {
            if (_currentUser.Role != "Admin")
            {
                btnNavDoctors.Enabled = false;
                btnNavDoctors.Text = "   Həkimlər (Admin)";
                UiStyle.StyleButton(btnNavDoctors, UiStyle.SidebarDark, UiStyle.TextMuted);
            }
        }

        private void WireEvents()
        {
            this.Load += (s, e) => LoadDashboardData();
            btnRefresh.Click += (s, e) => LoadDashboardData();

            btnNavPatients.Click += (s, e) =>
            {
                using (PatientsForm frm = new PatientsForm(_currentUser))
                {
                    frm.ShowDialog();
                }
                LoadDashboardData();
            };

            btnNavDoctors.Click += (s, e) =>
            {
                using (DoctorsForm frm = new DoctorsForm())
                {
                    frm.ShowDialog();
                }
                LoadDashboardData();
            };

            btnNavAppointments.Click += (s, e) => OpenAppointmentsForm();
            btnQuickAppointment.Click += (s, e) => OpenAppointmentsForm();

            btnLogout.Click += (s, e) =>
            {
                DialogResult res = MessageBox.Show(
                    "Hesabdan çıxmaq istədiyinizə əminsiniz?",
                    "Çıxış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (res == DialogResult.Yes)
                {
                    this.DialogResult = DialogResult.Retry;
                    this.Close();
                }
            };
        }

        private void OpenAppointmentsForm()
        {
            using (AppointmentsForm frm = new AppointmentsForm(_currentUser))
            {
                frm.ShowDialog();
            }
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                DashboardStats stats = _appointmentService.GetDashboardStats();
                lblKpiPatients.Text = stats.TotalPatients.ToString();
                lblKpiDoctors.Text = stats.TotalDoctors.ToString();
                lblKpiToday.Text = stats.TodayAppointments.ToString();
                lblKpiRevenue.Text = _currentUser.Role == "Admin"
                    ? stats.CompletedRevenue.ToString("0.00") + " AZN"
                    : "*** AZN";

                dgvRecent.DataSource = _appointmentService.GetAll("Hamısı", null);

                string[] hiddenCols = { "AppointmentId", "PatientId", "DoctorId", "CreatedAt", "Notes" };
                foreach (string col in hiddenCols)
                {
                    if (dgvRecent.Columns[col] != null)
                        dgvRecent.Columns[col].Visible = false;
                }

                if (dgvRecent.Columns["PatientName"] != null) dgvRecent.Columns["PatientName"].HeaderText = "Pasiyent";
                if (dgvRecent.Columns["PatientFin"] != null) dgvRecent.Columns["PatientFin"].HeaderText = "FİN Kod";
                if (dgvRecent.Columns["DoctorName"] != null) dgvRecent.Columns["DoctorName"].HeaderText = "Həkim";
                if (dgvRecent.Columns["DepartmentName"] != null) dgvRecent.Columns["DepartmentName"].HeaderText = "Şöbə";
                if (dgvRecent.Columns["AppointmentDate"] != null)
                {
                    dgvRecent.Columns["AppointmentDate"].HeaderText = "Tarix";
                    dgvRecent.Columns["AppointmentDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
                if (dgvRecent.Columns["AppointmentTime"] != null) dgvRecent.Columns["AppointmentTime"].HeaderText = "Saat";
                if (dgvRecent.Columns["Fee"] != null)
                {
                    dgvRecent.Columns["Fee"].HeaderText = "Məbləğ";
                    dgvRecent.Columns["Fee"].DefaultCellStyle.Format = "0.00 'AZN'";
                }
                if (dgvRecent.Columns["Status"] != null) dgvRecent.Columns["Status"].HeaderText = "Status";

                UiStyle.ApplyStatusColors(dgvRecent, "Status");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məlumatlar yüklənərkən xəta baş verdi: " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}