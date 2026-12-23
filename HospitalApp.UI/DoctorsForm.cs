using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HospitalApp.Business;
using HospitalApp.Entities;

namespace HospitalApp.UI
{
    public partial class DoctorsForm : Form
    {
        private DoctorService _doctorService = new DoctorService();
        private DepartmentService _departmentService = new DepartmentService();
        private int _selectedDoctorId = 0;

        public DoctorsForm()
        {
            InitializeComponent();
            ApplyStyles();
            WireEvents();
        }

        private void ApplyStyles()
        {
            UiStyle.StyleButton(btnAdd, UiStyle.PrimaryTeal, Color.White);
            UiStyle.StyleButton(btnUpdate, UiStyle.AccentBlue, Color.White);
            UiStyle.StyleButton(btnDelete, UiStyle.DangerRed, Color.White);
            UiStyle.StyleButton(btnClear, UiStyle.BorderGray, UiStyle.TextDark);
            UiStyle.StyleButton(btnAddDept, UiStyle.PrimaryTeal, Color.White);
            UiStyle.StyleGrid(dgvDoctors);
        }

        private void WireEvents()
        {
            this.Load += (s, e) =>
            {
                LoadDepartments();
                LoadDoctors();
            };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearFields();
            btnAddDept.Click += BtnAddDept_Click;
            dgvDoctors.CellClick += DgvDoctors_CellClick;
        }

        private void LoadDepartments()
        {
            try
            {
                List<Department> list = _departmentService.GetAll();
                cmbDepartment.DataSource = list;
                cmbDepartment.DisplayMember = "Name";
                cmbDepartment.ValueMember = "DepartmentId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şöbələr yüklənərkən xəta: " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadDoctors()
        {
            try
            {
                List<Doctor> list = _doctorService.GetAll();
                dgvDoctors.DataSource = list;
                lblCount.Text = "Cəmi: " + list.Count;

                string[] hiddenCols = { "DoctorId", "DepartmentId", "DisplayText" };
                foreach (string col in hiddenCols)
                {
                    if (dgvDoctors.Columns[col] != null)
                        dgvDoctors.Columns[col].Visible = false;
                }

                if (dgvDoctors.Columns["FullName"] != null) dgvDoctors.Columns["FullName"].HeaderText = "Ad Soyad";
                if (dgvDoctors.Columns["DepartmentName"] != null) dgvDoctors.Columns["DepartmentName"].HeaderText = "Şöbə";
                if (dgvDoctors.Columns["Phone"] != null) dgvDoctors.Columns["Phone"].HeaderText = "Telefon";
                if (dgvDoctors.Columns["Fee"] != null)
                {
                    dgvDoctors.Columns["Fee"].HeaderText = "Qəbul haqqı";
                    dgvDoctors.Columns["Fee"].DefaultCellStyle.Format = "0.00 'AZN'";
                }
                if (dgvDoctors.Columns["Experience"] != null) dgvDoctors.Columns["Experience"].HeaderText = "Təcrübə (il)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Həkim siyahısı yüklənərkən xəta: " + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool TryReadDoctorForm(out Doctor doctor)
        {
            doctor = null;

            if (!decimal.TryParse(txtFee.Text.Trim(), out decimal fee) || fee <= 0)
            {
                MessageBox.Show("Qəbul haqqı 0-dan böyük düzgün ədəd olmalıdır!",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int exp = 0;
            if (!string.IsNullOrWhiteSpace(txtExperience.Text))
            {
                if (!int.TryParse(txtExperience.Text.Trim(), out exp) || exp < 0)
                {
                    MessageBox.Show("Təcrübə 0 və ya müsbət tam ədəd olmalıdır!",
                        "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            if (cmbDepartment.SelectedValue == null)
            {
                MessageBox.Show("Şöbə seçilməlidir!",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            doctor = new Doctor();
            doctor.DoctorId = _selectedDoctorId;
            doctor.FullName = txtFullName.Text;
            doctor.Phone = txtPhone.Text;
            doctor.Fee = fee;
            doctor.Experience = exp;
            doctor.DepartmentId = Convert.ToInt32(cmbDepartment.SelectedValue);
            return true;
        }

        private void ClearFields()
        {
            _selectedDoctorId = 0;
            txtFullName.Clear();
            txtPhone.Clear();
            txtFee.Clear();
            txtExperience.Clear();
            if (cmbDepartment.Items.Count > 0) cmbDepartment.SelectedIndex = 0;
            txtFullName.Focus();
        }

        private void DgvDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDoctors.Rows[e.RowIndex];
            _selectedDoctorId = Convert.ToInt32(row.Cells["DoctorId"].Value);
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value == null ? "" : row.Cells["Phone"].Value.ToString();
            txtFee.Text = row.Cells["Fee"].Value.ToString();
            txtExperience.Text = row.Cells["Experience"].Value.ToString();
            cmbDepartment.SelectedValue = Convert.ToInt32(row.Cells["DepartmentId"].Value);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadDoctorForm(out Doctor doctor)) return;

            try
            {
                _doctorService.Add(doctor);
                LoadDoctors();
                ClearFields();
                MessageBox.Show("Yeni həkim uğurla əlavə edildi!",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedDoctorId == 0)
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən həkim seçin!",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadDoctorForm(out Doctor doctor)) return;

            try
            {
                _doctorService.Update(doctor);
                LoadDoctors();
                ClearFields();
                MessageBox.Show("Həkim məlumatları uğurla yeniləndi!",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedDoctorId == 0)
            {
                MessageBox.Show("Silmək üçün cədvəldən həkim seçin!",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Seçilmiş həkimi silmək istədiyinizə əminsiniz?",
                "Silmə təsdiqi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _doctorService.Delete(_selectedDoctorId);
                LoadDoctors();
                ClearFields();
                MessageBox.Show("Həkim uğurla silindi!",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAddDept_Click(object sender, EventArgs e)
        {
            try
            {
                _departmentService.Add(txtDeptName.Text);
                txtDeptName.Clear();
                LoadDepartments();
                MessageBox.Show("Yeni şöbə uğurla əlavə edildi!",
                    "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}