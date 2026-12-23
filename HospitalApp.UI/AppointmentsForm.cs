using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using HospitalApp.Business;
using HospitalApp.Entities;

namespace HospitalApp.UI
{
    public partial class AppointmentsForm : Form
    {
        private AppointmentService _appointmentService = new AppointmentService();
        private PatientService _patientService = new PatientService();
        private DoctorService _doctorService = new DoctorService();

        private Appointment _selectedAppointment = null;
        private bool _isLoaded = false;

        public AppointmentsForm() : this(null) { }

        public AppointmentsForm(User currentUser)
        {
            InitializeComponent();
            ApplyStyles();
            WireEvents();

            if (currentUser != null && currentUser.Role != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.BackColor = Color.FromArgb(148, 163, 184);
            }
        }

        private void ApplyStyles()
        {
            UiStyle.StyleButton(btnCreate, UiStyle.PrimaryTeal, Color.White);
            UiStyle.StyleButton(btnFilterReset, UiStyle.BorderGray, UiStyle.TextDark);
            UiStyle.StyleButton(btnComplete, UiStyle.AccentGreen, Color.White);
            UiStyle.StyleButton(btnCancel, UiStyle.AccentAmber, Color.White);
            UiStyle.StyleButton(btnExportReceipt, UiStyle.AccentBlue, Color.White);
            UiStyle.StyleButton(btnDelete, UiStyle.DangerRed, Color.White);
            UiStyle.StyleGrid(dgvAppointments);

            cmbFilterStatus.Items.AddRange(new object[] { "Hamısı", "Gözləmədə", "Tamamlandı", "Ləğv edildi" });
            cmbFilterStatus.SelectedIndex = 0;

            cmbTime.DataSource = AppointmentService.GetTimeSlots();
        }

        private void WireEvents()
        {
            this.Load += AppointmentsForm_Load;
            cmbDoctor.SelectedIndexChanged += (s, e) => UpdateFeePreview();

            cmbFilterStatus.SelectedIndexChanged += (s, e) =>
            {
                if (_isLoaded) LoadAppointments();
            };

            chkFilterDate.CheckedChanged += (s, e) =>
            {
                dtpFilterDate.Enabled = chkFilterDate.Checked;
                if (_isLoaded) LoadAppointments();
            };

            dtpFilterDate.ValueChanged += (s, e) =>
            {
                if (_isLoaded && chkFilterDate.Checked) LoadAppointments();
            };

            btnFilterReset.Click += (s, e) =>
            {
                _isLoaded = false;
                cmbFilterStatus.SelectedIndex = 0;
                chkFilterDate.Checked = false;
                dtpFilterDate.Enabled = false;
                dtpFilterDate.Value = DateTime.Today;
                _isLoaded = true;
                LoadAppointments();
            };

            btnCreate.Click += BtnCreate_Click;
            btnComplete.Click += (s, e) => ChangeStatus("Tamamlandı", false);
            btnCancel.Click += (s, e) => ChangeStatus("Ləğv edildi", true);
            btnExportReceipt.Click += BtnExportReceipt_Click;
            btnDelete.Click += BtnDelete_Click;
            dgvAppointments.CellClick += DgvAppointments_CellClick;
        }

        private void AppointmentsForm_Load(object sender, EventArgs e)
        {
            try
            {
                List<Patient> patients = _patientService.GetAll();
                cmbPatient.DataSource = patients;
                cmbPatient.DisplayMember = "DisplayText";
                cmbPatient.ValueMember = "PatientId";

                List<Doctor> doctors = _doctorService.GetAll();
                cmbDoctor.DataSource = doctors;
                cmbDoctor.DisplayMember = "DisplayText";
                cmbDoctor.ValueMember = "DoctorId";

                dtpDate.Value = DateTime.Today;
                dtpFilterDate.Value = DateTime.Today;

                UpdateFeePreview();
                LoadAppointments();
                _isLoaded = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məlumatlar yüklənərkən xəta: " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateFeePreview()
        {
            Doctor selected = cmbDoctor.SelectedItem as Doctor;
            if (selected != null)
                lblFeeInfo.Text = "Qəbul haqqı: " + selected.Fee.ToString("0.00") + " AZN (" + selected.DepartmentName + ")";
            else
                lblFeeInfo.Text = "Qəbul haqqı: 0.00 AZN";
        }

        private void LoadAppointments()
        {
            try
            {
                _selectedAppointment = null;
                string status = cmbFilterStatus.SelectedItem == null ? "Hamısı" : cmbFilterStatus.SelectedItem.ToString();
                DateTime? dateFilter = chkFilterDate.Checked ? (DateTime?)dtpFilterDate.Value.Date : null;

                List<Appointment> list = _appointmentService.GetAll(status, dateFilter);
                dgvAppointments.DataSource = list;
                lblCount.Text = "Cəmi: " + list.Count;

                string[] hiddenCols = { "AppointmentId", "PatientId", "DoctorId", "CreatedAt" };
                foreach (string col in hiddenCols)
                {
                    if (dgvAppointments.Columns[col] != null)
                        dgvAppointments.Columns[col].Visible = false;
                }

                if (dgvAppointments.Columns["PatientName"] != null) dgvAppointments.Columns["PatientName"].HeaderText = "Pasiyent";
                if (dgvAppointments.Columns["PatientFin"] != null) dgvAppointments.Columns["PatientFin"].HeaderText = "FİN Kod";
                if (dgvAppointments.Columns["DoctorName"] != null) dgvAppointments.Columns["DoctorName"].HeaderText = "Həkim";
                if (dgvAppointments.Columns["DepartmentName"] != null) dgvAppointments.Columns["DepartmentName"].HeaderText = "Şöbə";
                if (dgvAppointments.Columns["AppointmentDate"] != null)
                {
                    dgvAppointments.Columns["AppointmentDate"].HeaderText = "Tarix";
                    dgvAppointments.Columns["AppointmentDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
                if (dgvAppointments.Columns["AppointmentTime"] != null) dgvAppointments.Columns["AppointmentTime"].HeaderText = "Saat";
                if (dgvAppointments.Columns["Fee"] != null)
                {
                    dgvAppointments.Columns["Fee"].HeaderText = "Məbləğ";
                    dgvAppointments.Columns["Fee"].DefaultCellStyle.Format = "0.00 'AZN'";
                }
                if (dgvAppointments.Columns["Status"] != null) dgvAppointments.Columns["Status"].HeaderText = "Status";
                if (dgvAppointments.Columns["Notes"] != null) dgvAppointments.Columns["Notes"].HeaderText = "Qeyd";

                UiStyle.ApplyStatusColors(dgvAppointments, "Status");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Qəbullar yüklənərkən xəta: " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _selectedAppointment = dgvAppointments.Rows[e.RowIndex].DataBoundItem as Appointment;
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null || cmbDoctor.SelectedValue == null)
            {
                MessageBox.Show("Əvvəlcə pasiyent və həkim seçin!",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Appointment a = new Appointment();
                a.PatientId = Convert.ToInt32(cmbPatient.SelectedValue);
                a.DoctorId = Convert.ToInt32(cmbDoctor.SelectedValue);
                a.AppointmentDate = dtpDate.Value.Date;
                a.AppointmentTime = cmbTime.SelectedItem == null ? "" : cmbTime.SelectedItem.ToString();
                a.Notes = txtNotes.Text;

                _appointmentService.Create(a);
                txtNotes.Clear();
                LoadAppointments();

                MessageBox.Show("Yeni qəbul uğurla yaradıldı!",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ChangeStatus(string newStatus, bool askConfirmation)
        {
            if (_selectedAppointment == null)
            {
                MessageBox.Show("Əvvəlcə cədvəldən qəbul seçin!",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (askConfirmation)
            {
                DialogResult res = MessageBox.Show(
                    "Seçilmiş qəbulu ləğv etmək istədiyinizə əminsiniz? (Bu vaxt yenidən boşalacaq.)",
                    "Ləğv təsdiqi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (res != DialogResult.Yes) return;
            }

            try
            {
                _appointmentService.UpdateStatus(_selectedAppointment.AppointmentId, newStatus);
                LoadAppointments();
                MessageBox.Show("Qəbulun statusu '" + newStatus + "' olaraq yeniləndi!",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnExportReceipt_Click(object sender, EventArgs e)
        {
            if (_selectedAppointment == null)
            {
                MessageBox.Show("Talon yaratmaq üçün cədvəldən qəbul seçin!",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Mətn faylı (*.txt)|*.txt";
                sfd.FileName = "Talon_" + _selectedAppointment.PatientFin + "_" + _selectedAppointment.AppointmentDate.ToString("yyyyMMdd") + ".txt";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                    {
                        sw.WriteLine("==========================================");
                        sw.WriteLine("          HOSPITALAPP — QƏBUL TALONU      ");
                        sw.WriteLine("==========================================");
                        sw.WriteLine("Talon №        : " + _selectedAppointment.AppointmentId);
                        sw.WriteLine("Pasiyent       : " + _selectedAppointment.PatientName);
                        sw.WriteLine("FİN Kod        : " + _selectedAppointment.PatientFin);
                        sw.WriteLine("Şöbə           : " + _selectedAppointment.DepartmentName);
                        sw.WriteLine("Həkim          : " + _selectedAppointment.DoctorName);
                        sw.WriteLine("Tarix / Saat   : " + _selectedAppointment.AppointmentDate.ToString("dd.MM.yyyy") + " — " + _selectedAppointment.AppointmentTime);
                        sw.WriteLine("Qəbul haqqı    : " + _selectedAppointment.Fee.ToString("0.00") + " AZN");
                        sw.WriteLine("Status         : " + _selectedAppointment.Status);
                        sw.WriteLine("Qeyd           : " + (string.IsNullOrWhiteSpace(_selectedAppointment.Notes) ? "-" : _selectedAppointment.Notes));
                        sw.WriteLine("------------------------------------------");
                        sw.WriteLine("Çap tarixi     : " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                        sw.WriteLine("==========================================");
                    }

                    MessageBox.Show("Qəbul talonu uğurla yadda saxlanıldı!",
                        "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fayl yazılarkən xəta: " + ex.Message,
                        "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedAppointment == null)
            {
                MessageBox.Show("Silmək üçün cədvəldən qəbul seçin!",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Seçilmiş qəbul qeydini bazadan tam silmək istədiyinizə əminsiniz?",
                "Silmə təsdiqi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _appointmentService.Delete(_selectedAppointment.AppointmentId);
                LoadAppointments();
                MessageBox.Show("Qəbul qeydi silindi!",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}