namespace HospitalApp.UI
{
    partial class DoctorsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderLine = new System.Windows.Forms.Panel();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlList = new System.Windows.Forms.Panel();
            this.dgvDoctors = new System.Windows.Forms.DataGridView();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.pnlDeptForm = new System.Windows.Forms.Panel();
            this.btnAddDept = new System.Windows.Forms.Button();
            this.txtDeptName = new System.Windows.Forms.TextBox();
            this.lblDeptName = new System.Windows.Forms.Label();
            this.lblDeptTitle = new System.Windows.Forms.Label();
            this.pnlDeptBar = new System.Windows.Forms.Panel();
            this.pnlDoctorForm = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtExperience = new System.Windows.Forms.TextBox();
            this.lblExperience = new System.Windows.Forms.Label();
            this.txtFee = new System.Windows.Forms.TextBox();
            this.lblFee = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblDocFormTitle = new System.Windows.Forms.Label();
            this.pnlDocBar = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).BeginInit();
            this.pnlDeptForm.SuspendLayout();
            this.pnlDoctorForm.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblSub);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.pnlHeaderLine);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1060, 64);

            this.pnlHeaderLine.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlHeaderLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderLine.Size = new System.Drawing.Size(1060, 1);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Text = "Həkimlər və Şöbələr";

            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(22, 37);
            this.lblSub.Text = "Həkim siyahısı, qəbul qiymətləri və yeni şöbə əlavə edilməsi";

            // pnlBody
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlBody.Controls.Add(this.pnlList);
            this.pnlBody.Controls.Add(this.pnlDeptForm);
            this.pnlBody.Controls.Add(this.pnlDoctorForm);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Size = new System.Drawing.Size(1060, 556);

            // pnlDoctorForm
            this.pnlDoctorForm.BackColor = System.Drawing.Color.White;
            this.pnlDoctorForm.Controls.Add(this.btnClear);
            this.pnlDoctorForm.Controls.Add(this.btnDelete);
            this.pnlDoctorForm.Controls.Add(this.btnUpdate);
            this.pnlDoctorForm.Controls.Add(this.btnAdd);
            this.pnlDoctorForm.Controls.Add(this.txtExperience);
            this.pnlDoctorForm.Controls.Add(this.lblExperience);
            this.pnlDoctorForm.Controls.Add(this.txtFee);
            this.pnlDoctorForm.Controls.Add(this.lblFee);
            this.pnlDoctorForm.Controls.Add(this.txtPhone);
            this.pnlDoctorForm.Controls.Add(this.lblPhone);
            this.pnlDoctorForm.Controls.Add(this.cmbDepartment);
            this.pnlDoctorForm.Controls.Add(this.lblDepartment);
            this.pnlDoctorForm.Controls.Add(this.txtFullName);
            this.pnlDoctorForm.Controls.Add(this.lblFullName);
            this.pnlDoctorForm.Controls.Add(this.lblDocFormTitle);
            this.pnlDoctorForm.Controls.Add(this.pnlDocBar);
            this.pnlDoctorForm.Location = new System.Drawing.Point(20, 20);
            this.pnlDoctorForm.Size = new System.Drawing.Size(330, 392);

            this.pnlDocBar.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlDocBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDocBar.Size = new System.Drawing.Size(330, 4);

            this.lblDocFormTitle.AutoSize = true;
            this.lblDocFormTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblDocFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDocFormTitle.Location = new System.Drawing.Point(18, 16);
            this.lblDocFormTitle.Text = "Həkim Məlumatları";

            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblFullName.Location = new System.Drawing.Point(18, 50);
            this.lblFullName.Text = "Ad və Soyad *";

            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.Location = new System.Drawing.Point(18, 72);
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Size = new System.Drawing.Size(294, 25);

            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblDepartment.Location = new System.Drawing.Point(18, 108);
            this.lblDepartment.Text = "Şöbə *";

            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDepartment.FormattingEnabled = true;
            this.cmbDepartment.Location = new System.Drawing.Point(18, 130);
            this.cmbDepartment.Size = new System.Drawing.Size(294, 24);

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblPhone.Location = new System.Drawing.Point(18, 166);
            this.lblPhone.Text = "Telefon";

            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.Location = new System.Drawing.Point(18, 188);
            this.txtPhone.MaxLength = 25;
            this.txtPhone.Size = new System.Drawing.Size(294, 25);

            this.lblFee.AutoSize = true;
            this.lblFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFee.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblFee.Location = new System.Drawing.Point(18, 224);
            this.lblFee.Text = "Qəbul haqqı (AZN) *";

            this.txtFee.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFee.Location = new System.Drawing.Point(18, 246);
            this.txtFee.Size = new System.Drawing.Size(140, 25);

            this.lblExperience.AutoSize = true;
            this.lblExperience.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblExperience.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblExperience.Location = new System.Drawing.Point(172, 224);
            this.lblExperience.Text = "Təcrübə (il)";

            this.txtExperience.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtExperience.Location = new System.Drawing.Point(172, 246);
            this.txtExperience.Size = new System.Drawing.Size(140, 25);

            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.Location = new System.Drawing.Point(18, 294);
            this.btnAdd.Size = new System.Drawing.Size(140, 36);
            this.btnAdd.Text = "Əlavə et";

            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.Location = new System.Drawing.Point(172, 294);
            this.btnUpdate.Size = new System.Drawing.Size(140, 36);
            this.btnUpdate.Text = "Yenilə";

            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Location = new System.Drawing.Point(18, 340);
            this.btnDelete.Size = new System.Drawing.Size(140, 36);
            this.btnDelete.Text = "Sil";

            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.Location = new System.Drawing.Point(172, 340);
            this.btnClear.Size = new System.Drawing.Size(140, 36);
            this.btnClear.Text = "Təmizlə";

            // pnlDeptForm
            this.pnlDeptForm.BackColor = System.Drawing.Color.White;
            this.pnlDeptForm.Controls.Add(this.btnAddDept);
            this.pnlDeptForm.Controls.Add(this.txtDeptName);
            this.pnlDeptForm.Controls.Add(this.lblDeptName);
            this.pnlDeptForm.Controls.Add(this.lblDeptTitle);
            this.pnlDeptForm.Controls.Add(this.pnlDeptBar);
            this.pnlDeptForm.Location = new System.Drawing.Point(20, 428);
            this.pnlDeptForm.Size = new System.Drawing.Size(330, 108);

            this.pnlDeptBar.BackColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.pnlDeptBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDeptBar.Size = new System.Drawing.Size(330, 4);

            this.lblDeptTitle.AutoSize = true;
            this.lblDeptTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDeptTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDeptTitle.Location = new System.Drawing.Point(18, 14);
            this.lblDeptTitle.Text = "Yeni Şöbə Əlavə Et";

            this.lblDeptName.AutoSize = true;
            this.lblDeptName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDeptName.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDeptName.Location = new System.Drawing.Point(18, 42);
            this.lblDeptName.Text = "Şöbə adı";

            this.txtDeptName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDeptName.Location = new System.Drawing.Point(18, 62);
            this.txtDeptName.MaxLength = 60;
            this.txtDeptName.Size = new System.Drawing.Size(194, 24);

            this.btnAddDept.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddDept.Location = new System.Drawing.Point(220, 60);
            this.btnAddDept.Size = new System.Drawing.Size(92, 30);
            this.btnAddDept.Text = "Əlavə et";

            // pnlList
            this.pnlList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlList.BackColor = System.Drawing.Color.White;
            this.pnlList.Controls.Add(this.dgvDoctors);
            this.pnlList.Controls.Add(this.lblCount);
            this.pnlList.Controls.Add(this.lblListTitle);
            this.pnlList.Location = new System.Drawing.Point(370, 20);
            this.pnlList.Size = new System.Drawing.Size(670, 516);

            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblListTitle.Location = new System.Drawing.Point(18, 18);
            this.lblListTitle.Text = "Həkim Siyahısı";

            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.lblCount.Location = new System.Drawing.Point(518, 20);
            this.lblCount.Size = new System.Drawing.Size(134, 22);
            this.lblCount.Text = "Cəmi: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.dgvDoctors.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvDoctors.Location = new System.Drawing.Point(18, 54);
            this.dgvDoctors.Size = new System.Drawing.Size(634, 444);

            // DoctorsForm
            this.ClientSize = new System.Drawing.Size(1060, 620);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1060, 650);
            this.Name = "DoctorsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "HospitalApp — Həkimlər və Şöbələr";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).EndInit();
            this.pnlDeptForm.ResumeLayout(false);
            this.pnlDeptForm.PerformLayout();
            this.pnlDoctorForm.ResumeLayout(false);
            this.pnlDoctorForm.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderLine;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlDoctorForm;
        private System.Windows.Forms.Panel pnlDocBar;
        private System.Windows.Forms.Label lblDocFormTitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblFee;
        private System.Windows.Forms.TextBox txtFee;
        private System.Windows.Forms.Label lblExperience;
        private System.Windows.Forms.TextBox txtExperience;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel pnlDeptForm;
        private System.Windows.Forms.Panel pnlDeptBar;
        private System.Windows.Forms.Label lblDeptTitle;
        private System.Windows.Forms.Label lblDeptName;
        private System.Windows.Forms.TextBox txtDeptName;
        private System.Windows.Forms.Button btnAddDept;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvDoctors;
    }
}