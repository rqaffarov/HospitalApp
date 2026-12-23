using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HospitalApp.Business;
using HospitalApp.Entities;

namespace HospitalApp.UI
{
    public partial class PatientsForm : Form
    {
        private PatientService _patientService = new PatientService();
        private int _selectedPatientId = 0;

        public PatientsForm() : this(null) { }

        public PatientsForm(User currentUser)
        {
            InitializeComponent();
            ApplyStyles();
            WireEvents();

            if (currentUser != null && currentUser.Role != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.BackColor = Color.FromArgb(148, 163, 184);
                btnUpdate.Enabled = false;
                btnUpdate.BackColor = Color.FromArgb(148, 163, 184);
            }
        }

        private void ApplyStyles()
        {
            UiStyle.StyleButton(btnAdd, UiStyle.PrimaryTeal, Color.White);
            UiStyle.StyleButton(btnUpdate, UiStyle.AccentBlue, Color.White);
            UiStyle.StyleButton(btnDelete, UiStyle.DangerRed, Color.White);
            UiStyle.StyleButton(btnClear, UiStyle.BorderGray, UiStyle.TextDark);
            UiStyle.StyleGrid(dgvPatients);

            cmbGender.Items.AddRange(new object[] { "Kişi", "Qadın" });
            cmbGender.SelectedIndex = 0;
        }

        private void WireEvents()
        {
            this.Load += (s, e) => LoadPatients("");
            txtSearch.TextChanged += (s, e) => LoadPatients(txtSearch.Text);
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearFields();
            dgvPatients.CellClick += DgvPatients_CellClick;
        }

        private void LoadPatients(string keyword)
        {
            try
            {
                List<Patient> list = _patientService.Search(keyword);
                dgvPatients.DataSource = list;
                lblCount.Text = "Cəmi: " + list.Count;

                string[] hiddenCols = { "PatientId", "CreatedAt", "DisplayText" };
                foreach (string col in hiddenCols)
                {
                    if (dgvPatients.Columns[col] != null)
                        dgvPatients.Columns[col].Visible = false;
                }

                if (dgvPatients.Columns["FinCode"] != null) dgvPatients.Columns["FinCode"].HeaderText = "FİN Kod";
                if (dgvPatients.Columns["FullName"] != null) dgvPatients.Columns["FullName"].HeaderText = "Ad Soyad";
                if (dgvPatients.Columns["Phone"] != null) dgvPatients.Columns["Phone"].HeaderText = "Telefon";
                if (dgvPatients.Columns["BirthDate"] != null)
                {
                    dgvPatients.Columns["BirthDate"].HeaderText = "Doğum tarixi";
                    dgvPatients.Columns["BirthDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
                if (dgvPatients.Columns["Gender"] != null) dgvPatients.Columns["Gender"].HeaderText = "Cins";
                if (dgvPatients.Columns["Address"] != null) dgvPatients.Columns["Address"].HeaderText = "Ünvan";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pasiyent siyahısı yüklənərkən xəta: " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Patient ReadForm()
        {
            Patient p = new Patient();
            p.PatientId = _selectedPatientId;
            p.FinCode = txtFin.Text;
            p.FullName = txtFullName.Text;
            p.Phone = txtPhone.Text;
            p.BirthDate = dtpBirthDate.Value.Date;
            p.Gender = cmbGender.SelectedItem == null ? "" : cmbGender.SelectedItem.ToString();
            p.Address = txtAddress.Text;
            return p;
        }

        private void ClearFields()
        {
            _selectedPatientId = 0;
            txtFin.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            dtpBirthDate.Value = new DateTime(1995, 1, 1);
            cmbGender.SelectedIndex = 0;
            txtFin.Focus();
        }

        private void DgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPatients.Rows[e.RowIndex];
            _selectedPatientId = Convert.ToInt32(row.Cells["PatientId"].Value);
            txtFin.Text = row.Cells["FinCode"].Value.ToString();
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            dtpBirthDate.Value = Convert.ToDateTime(row.Cells["BirthDate"].Value);
            cmbGender.SelectedItem = row.Cells["Gender"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value == null ? "" : row.Cells["Address"].Value.ToString();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _patientService.Add(ReadForm());
                LoadPatients(txtSearch.Text);
                ClearFields();
                MessageBox.Show("Yeni pasiyent uğurla qeydiyyata alındı!",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                _patientService.Update(ReadForm());
                LoadPatients(txtSearch.Text);
                ClearFields();
                MessageBox.Show("Pasiyent məlumatları uğurla yeniləndi!",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedPatientId == 0)
            {
                MessageBox.Show("Silmək üçün cədvəldən pasiyent seçin!",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Seçilmiş pasiyenti silmək istədiyinizə əminsiniz?",
                "Silmə təsdiqi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _patientService.Delete(_selectedPatientId);
                LoadPatients(txtSearch.Text);
                ClearFields();
                MessageBox.Show("Pasiyent uğurla silindi!",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}