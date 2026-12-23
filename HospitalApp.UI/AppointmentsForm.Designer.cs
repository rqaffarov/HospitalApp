namespace HospitalApp.UI
{
    partial class AppointmentsForm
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
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnExportReceipt = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnFilterReset = new System.Windows.Forms.Button();
            this.dtpFilterDate = new System.Windows.Forms.DateTimePicker();
            this.chkFilterDate = new System.Windows.Forms.CheckBox();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.lblFilterStatus = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlSep = new System.Windows.Forms.Panel();
            this.btnCreate = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.cmbTime = new System.Windows.Forms.ComboBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.pnlFeeBox = new System.Windows.Forms.Panel();
            this.lblFeeInfo = new System.Windows.Forms.Label();
            this.cmbDoctor = new System.Windows.Forms.ComboBox();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.cmbPatient = new System.Windows.Forms.ComboBox();
            this.lblPatient = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlFormBar = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.pnlForm.SuspendLayout();
            this.pnlFeeBox.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblSub);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.pnlHeaderLine);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1120, 64);

            this.pnlHeaderLine.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlHeaderLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderLine.Size = new System.Drawing.Size(1120, 1);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Text = "Qəbullar (Randevu İdarəetməsi)";

            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(22, 37);
            this.lblSub.Text = "Qəbula yazılma, vaxt toqquşması nəzarəti, status yeniləmə və talon (.txt) ixracı";

            // pnlBody
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlBody.Controls.Add(this.pnlList);
            this.pnlBody.Controls.Add(this.pnlForm);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Size = new System.Drawing.Size(1120, 586);

            // pnlForm
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Controls.Add(this.lblHint);
            this.pnlForm.Controls.Add(this.pnlSep);
            this.pnlForm.Controls.Add(this.btnCreate);
            this.pnlForm.Controls.Add(this.txtNotes);
            this.pnlForm.Controls.Add(this.lblNotes);
            this.pnlForm.Controls.Add(this.cmbTime);
            this.pnlForm.Controls.Add(this.lblTime);
            this.pnlForm.Controls.Add(this.dtpDate);
            this.pnlForm.Controls.Add(this.lblDate);
            this.pnlForm.Controls.Add(this.pnlFeeBox);
            this.pnlForm.Controls.Add(this.cmbDoctor);
            this.pnlForm.Controls.Add(this.lblDoctor);
            this.pnlForm.Controls.Add(this.cmbPatient);
            this.pnlForm.Controls.Add(this.lblPatient);
            this.pnlForm.Controls.Add(this.lblFormTitle);
            this.pnlForm.Controls.Add(this.pnlFormBar);
            this.pnlForm.Location = new System.Drawing.Point(20, 20);
            this.pnlForm.Size = new System.Drawing.Size(340, 546);

            this.pnlFormBar.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnlFormBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFormBar.Size = new System.Drawing.Size(340, 4);

            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblFormTitle.Location = new System.Drawing.Point(18, 16);
            this.lblFormTitle.Text = "Yeni Qəbul Yarat";

            this.lblPatient.AutoSize = true;
            this.lblPatient.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPatient.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblPatient.Location = new System.Drawing.Point(18, 50);
            this.lblPatient.Text = "Pasiyent *";

            this.cmbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPatient.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPatient.FormattingEnabled = true;
            this.cmbPatient.Location = new System.Drawing.Point(18, 72);
            this.cmbPatient.Size = new System.Drawing.Size(304, 24);

            this.lblDoctor.AutoSize = true;
            this.lblDoctor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDoctor.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblDoctor.Location = new System.Drawing.Point(18, 108);
            this.lblDoctor.Text = "Həkim *";

            this.cmbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoctor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDoctor.FormattingEnabled = true;
            this.cmbDoctor.Location = new System.Drawing.Point(18, 130);
            this.cmbDoctor.Size = new System.Drawing.Size(304, 24);

            this.pnlFeeBox.BackColor = System.Drawing.Color.FromArgb(240, 253, 250);
            this.pnlFeeBox.Controls.Add(this.lblFeeInfo);
            this.pnlFeeBox.Location = new System.Drawing.Point(18, 166);
            this.pnlFeeBox.Size = new System.Drawing.Size(304, 38);

            this.lblFeeInfo.AutoSize = true;
            this.lblFeeInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFeeInfo.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblFeeInfo.Location = new System.Drawing.Point(10, 10);
            this.lblFeeInfo.Text = "Qəbul haqqı: 0.00 AZN";

            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblDate.Location = new System.Drawing.Point(18, 216);
            this.lblDate.Text = "Qəbul tarixi *";

            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(18, 238);
            this.dtpDate.Size = new System.Drawing.Size(165, 24);

            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTime.Location = new System.Drawing.Point(196, 216);
            this.lblTime.Text = "Saat *";

            this.cmbTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTime.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbTime.FormattingEnabled = true;
            this.cmbTime.Location = new System.Drawing.Point(196, 238);
            this.cmbTime.Size = new System.Drawing.Size(126, 24);

            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNotes.Location = new System.Drawing.Point(18, 274);
            this.lblNotes.Text = "Şikayət / Qeyd";

            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNotes.Location = new System.Drawing.Point(18, 296);
            this.txtNotes.MaxLength = 250;
            this.txtNotes.Multiline = true;
            this.txtNotes.Size = new System.Drawing.Size(304, 68);

            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreate.Location = new System.Drawing.Point(18, 382);
            this.btnCreate.Size = new System.Drawing.Size(304, 40);
            this.btnCreate.Text = "Qəbul Yarat";

            this.pnlSep.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlSep.Location = new System.Drawing.Point(18, 438);
            this.pnlSep.Size = new System.Drawing.Size(304, 1);

            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblHint.Location = new System.Drawing.Point(18, 450);
            this.lblHint.Size = new System.Drawing.Size(304, 80);
            this.lblHint.Text = "Biznes qaydaları:\r\n• Keçmiş tarixə qəbul yazıla bilməz.\r\n• Eyni həkim, tarix və saatda yalnız 1 aktiv qəbul olur.\r\n• Ləğv edilmiş qəbulun vaxtı avtomatik boşalır.";

            // pnlList
            this.pnlList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlList.BackColor = System.Drawing.Color.White;
            this.pnlList.Controls.Add(this.btnDelete);
            this.pnlList.Controls.Add(this.btnExportReceipt);
            this.pnlList.Controls.Add(this.btnCancel);
            this.pnlList.Controls.Add(this.btnComplete);
            this.pnlList.Controls.Add(this.dgvAppointments);
            this.pnlList.Controls.Add(this.lblCount);
            this.pnlList.Controls.Add(this.btnFilterReset);
            this.pnlList.Controls.Add(this.dtpFilterDate);
            this.pnlList.Controls.Add(this.chkFilterDate);
            this.pnlList.Controls.Add(this.cmbFilterStatus);
            this.pnlList.Controls.Add(this.lblFilterStatus);
            this.pnlList.Location = new System.Drawing.Point(380, 20);
            this.pnlList.Size = new System.Drawing.Size(720, 546);

            this.lblFilterStatus.AutoSize = true;
            this.lblFilterStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFilterStatus.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblFilterStatus.Location = new System.Drawing.Point(18, 20);
            this.lblFilterStatus.Text = "Status:";

            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFilterStatus.FormattingEnabled = true;
            this.cmbFilterStatus.Location = new System.Drawing.Point(70, 17);
            this.cmbFilterStatus.Size = new System.Drawing.Size(130, 23);

            this.chkFilterDate.AutoSize = true;
            this.chkFilterDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkFilterDate.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.chkFilterDate.Location = new System.Drawing.Point(216, 19);
            this.chkFilterDate.Text = "Tarixə görə:";

            this.dtpFilterDate.Enabled = false;
            this.dtpFilterDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFilterDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFilterDate.Location = new System.Drawing.Point(314, 17);
            this.dtpFilterDate.Size = new System.Drawing.Size(120, 23);

            this.btnFilterReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFilterReset.Location = new System.Drawing.Point(446, 15);
            this.btnFilterReset.Size = new System.Drawing.Size(86, 28);
            this.btnFilterReset.Text = "Sıfırla";

            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.lblCount.Location = new System.Drawing.Point(560, 19);
            this.lblCount.Size = new System.Drawing.Size(142, 22);
            this.lblCount.Text = "Cəmi: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.dgvAppointments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvAppointments.Location = new System.Drawing.Point(18, 56);
            this.dgvAppointments.Size = new System.Drawing.Size(684, 418);

            this.btnComplete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnComplete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnComplete.Location = new System.Drawing.Point(18, 490);
            this.btnComplete.Size = new System.Drawing.Size(155, 38);
            this.btnComplete.Text = "Tamamlandı";

            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(183, 490);
            this.btnCancel.Size = new System.Drawing.Size(145, 38);
            this.btnCancel.Text = "Ləğv et";

            this.btnExportReceipt.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnExportReceipt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExportReceipt.Location = new System.Drawing.Point(338, 490);
            this.btnExportReceipt.Size = new System.Drawing.Size(185, 38);
            this.btnExportReceipt.Text = "Talon / Qəbz (.txt)";

            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Location = new System.Drawing.Point(533, 490);
            this.btnDelete.Size = new System.Drawing.Size(100, 38);
            this.btnDelete.Text = "Sil";

            // AppointmentsForm
            this.ClientSize = new System.Drawing.Size(1120, 650);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1120, 680);
            this.Name = "AppointmentsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "HospitalApp — Qəbullar (Randevu)";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlFeeBox.ResumeLayout(false);
            this.pnlFeeBox.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderLine;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Panel pnlFormBar;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.ComboBox cmbPatient;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.ComboBox cmbDoctor;
        private System.Windows.Forms.Panel pnlFeeBox;
        private System.Windows.Forms.Label lblFeeInfo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.ComboBox cmbTime;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Panel pnlSep;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.CheckBox chkFilterDate;
        private System.Windows.Forms.DateTimePicker dtpFilterDate;
        private System.Windows.Forms.Button btnFilterReset;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Button btnComplete;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnExportReceipt;
        private System.Windows.Forms.Button btnDelete;
    }
}