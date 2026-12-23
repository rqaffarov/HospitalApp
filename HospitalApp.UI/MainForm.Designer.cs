namespace HospitalApp.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlUserBox = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.btnNavAppointments = new System.Windows.Forms.Button();
            this.btnNavDoctors = new System.Windows.Forms.Button();
            this.btnNavPatients = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlLogoAccent = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlHeaderLine = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlTableCard = new System.Windows.Forms.Panel();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.btnQuickAppointment = new System.Windows.Forms.Button();
            this.lblTableTitle = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblKpiRevenue = new System.Windows.Forms.Label();
            this.lblCard4Title = new System.Windows.Forms.Label();
            this.pnlCard4Bar = new System.Windows.Forms.Panel();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblKpiToday = new System.Windows.Forms.Label();
            this.lblCard3Title = new System.Windows.Forms.Label();
            this.pnlCard3Bar = new System.Windows.Forms.Panel();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblKpiDoctors = new System.Windows.Forms.Label();
            this.lblCard2Title = new System.Windows.Forms.Label();
            this.pnlCard2Bar = new System.Windows.Forms.Panel();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblKpiPatients = new System.Windows.Forms.Label();
            this.lblCard1Title = new System.Windows.Forms.Label();
            this.pnlCard1Bar = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlUserBox.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.pnlCard4.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.SuspendLayout();

            // pnlSidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlSidebar.Controls.Add(this.pnlUserBox);
            this.pnlSidebar.Controls.Add(this.btnNavAppointments);
            this.pnlSidebar.Controls.Add(this.btnNavDoctors);
            this.pnlSidebar.Controls.Add(this.btnNavPatients);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.lblBrandSub);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.pnlLogoAccent);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 650);

            // pnlLogoAccent
            this.pnlLogoAccent.BackColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.pnlLogoAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogoAccent.Size = new System.Drawing.Size(230, 6);

            // lblBrand
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(22, 26);
            this.lblBrand.Text = "HospitalApp";

            // lblBrandSub
            this.lblBrandSub.AutoSize = true;
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(94, 234, 212);
            this.lblBrandSub.Location = new System.Drawing.Point(25, 60);
            this.lblBrandSub.Text = "Qeydiyyat Sistemi";

            // Nav buttons
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.Location = new System.Drawing.Point(14, 115);
            this.btnNavDashboard.Size = new System.Drawing.Size(202, 44);
            this.btnNavDashboard.Text = "   Əsas Panel";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnNavPatients.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavPatients.Location = new System.Drawing.Point(14, 168);
            this.btnNavPatients.Size = new System.Drawing.Size(202, 44);
            this.btnNavPatients.Text = "   Pasiyentlər";
            this.btnNavPatients.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnNavDoctors.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavDoctors.Location = new System.Drawing.Point(14, 221);
            this.btnNavDoctors.Size = new System.Drawing.Size(202, 44);
            this.btnNavDoctors.Text = "   Həkimlər və Şöbələr";
            this.btnNavDoctors.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnNavAppointments.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavAppointments.Location = new System.Drawing.Point(14, 274);
            this.btnNavAppointments.Size = new System.Drawing.Size(202, 44);
            this.btnNavAppointments.Text = "   Qəbullar (Randevu)";
            this.btnNavAppointments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // pnlUserBox
            this.pnlUserBox.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlUserBox.Controls.Add(this.btnLogout);
            this.pnlUserBox.Controls.Add(this.lblUserRole);
            this.pnlUserBox.Controls.Add(this.lblUserName);
            this.pnlUserBox.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUserBox.Size = new System.Drawing.Size(230, 118);

            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(18, 16);
            this.lblUserName.Text = "İstifadəçi";

            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblUserRole.Location = new System.Drawing.Point(18, 38);
            this.lblUserRole.Text = "Rol";

            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Location = new System.Drawing.Point(18, 68);
            this.btnLogout.Size = new System.Drawing.Size(194, 34);
            this.btnLogout.Text = "Hesabdan Çıxış";

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.btnRefresh);
            this.pnlHeader.Controls.Add(this.lblDate);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Controls.Add(this.pnlHeaderLine);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(890, 68);

            this.pnlHeaderLine.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlHeaderLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderLine.Size = new System.Drawing.Size(890, 1);

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPageTitle.Location = new System.Drawing.Point(24, 18);
            this.lblPageTitle.Text = "İdarəetmə Paneli";

            this.lblDate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDate.Location = new System.Drawing.Point(565, 24);
            this.lblDate.Size = new System.Drawing.Size(195, 22);
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDate.Text = "Tarix";

            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Location = new System.Drawing.Point(772, 18);
            this.btnRefresh.Size = new System.Drawing.Size(94, 32);
            this.btnRefresh.Text = "Yenilə";

            // pnlContent
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlContent.Controls.Add(this.pnlTableCard);
            this.pnlContent.Controls.Add(this.pnlCard4);
            this.pnlContent.Controls.Add(this.pnlCard3);
            this.pnlContent.Controls.Add(this.pnlCard2);
            this.pnlContent.Controls.Add(this.pnlCard1);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Size = new System.Drawing.Size(890, 582);

            // KPI Card 1
            this.pnlCard1.BackColor = System.Drawing.Color.White;
            this.pnlCard1.Controls.Add(this.lblKpiPatients);
            this.pnlCard1.Controls.Add(this.lblCard1Title);
            this.pnlCard1.Controls.Add(this.pnlCard1Bar);
            this.pnlCard1.Location = new System.Drawing.Point(24, 24);
            this.pnlCard1.Size = new System.Drawing.Size(197, 105);

            this.pnlCard1Bar.BackColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.pnlCard1Bar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCard1Bar.Size = new System.Drawing.Size(197, 5);

            this.lblCard1Title.AutoSize = true;
            this.lblCard1Title.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCard1Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCard1Title.Location = new System.Drawing.Point(16, 20);
            this.lblCard1Title.Text = "Ümumi Pasiyent";

            this.lblKpiPatients.AutoSize = true;
            this.lblKpiPatients.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiPatients.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKpiPatients.Location = new System.Drawing.Point(16, 48);
            this.lblKpiPatients.Text = "0";

            // KPI Card 2
            this.pnlCard2.BackColor = System.Drawing.Color.White;
            this.pnlCard2.Controls.Add(this.lblKpiDoctors);
            this.pnlCard2.Controls.Add(this.lblCard2Title);
            this.pnlCard2.Controls.Add(this.pnlCard2Bar);
            this.pnlCard2.Location = new System.Drawing.Point(239, 24);
            this.pnlCard2.Size = new System.Drawing.Size(197, 105);

            this.pnlCard2Bar.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlCard2Bar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCard2Bar.Size = new System.Drawing.Size(197, 5);

            this.lblCard2Title.AutoSize = true;
            this.lblCard2Title.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCard2Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCard2Title.Location = new System.Drawing.Point(16, 20);
            this.lblCard2Title.Text = "Həkim Sayı";

            this.lblKpiDoctors.AutoSize = true;
            this.lblKpiDoctors.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiDoctors.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKpiDoctors.Location = new System.Drawing.Point(16, 48);
            this.lblKpiDoctors.Text = "0";

            // KPI Card 3
            this.pnlCard3.BackColor = System.Drawing.Color.White;
            this.pnlCard3.Controls.Add(this.lblKpiToday);
            this.pnlCard3.Controls.Add(this.lblCard3Title);
            this.pnlCard3.Controls.Add(this.pnlCard3Bar);
            this.pnlCard3.Location = new System.Drawing.Point(454, 24);
            this.pnlCard3.Size = new System.Drawing.Size(197, 105);

            this.pnlCard3Bar.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnlCard3Bar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCard3Bar.Size = new System.Drawing.Size(197, 5);

            this.lblCard3Title.AutoSize = true;
            this.lblCard3Title.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCard3Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCard3Title.Location = new System.Drawing.Point(16, 20);
            this.lblCard3Title.Text = "Bu Günkü Qəbullar";

            this.lblKpiToday.AutoSize = true;
            this.lblKpiToday.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiToday.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKpiToday.Location = new System.Drawing.Point(16, 48);
            this.lblKpiToday.Text = "0";

            // KPI Card 4
            this.pnlCard4.BackColor = System.Drawing.Color.White;
            this.pnlCard4.Controls.Add(this.lblKpiRevenue);
            this.pnlCard4.Controls.Add(this.lblCard4Title);
            this.pnlCard4.Controls.Add(this.pnlCard4Bar);
            this.pnlCard4.Location = new System.Drawing.Point(669, 24);
            this.pnlCard4.Size = new System.Drawing.Size(197, 105);

            this.pnlCard4Bar.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.pnlCard4Bar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCard4Bar.Size = new System.Drawing.Size(197, 5);

            this.lblCard4Title.AutoSize = true;
            this.lblCard4Title.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCard4Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCard4Title.Location = new System.Drawing.Point(16, 20);
            this.lblCard4Title.Text = "Tamamlanmış Gəlir";

            this.lblKpiRevenue.AutoSize = true;
            this.lblKpiRevenue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiRevenue.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.lblKpiRevenue.Location = new System.Drawing.Point(16, 52);
            this.lblKpiRevenue.Text = "0.00 AZN";

            // pnlTableCard
            this.pnlTableCard.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlTableCard.BackColor = System.Drawing.Color.White;
            this.pnlTableCard.Controls.Add(this.dgvRecent);
            this.pnlTableCard.Controls.Add(this.btnQuickAppointment);
            this.pnlTableCard.Controls.Add(this.lblTableTitle);
            this.pnlTableCard.Location = new System.Drawing.Point(24, 150);
            this.pnlTableCard.Size = new System.Drawing.Size(842, 408);

            this.lblTableTitle.AutoSize = true;
            this.lblTableTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTableTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTableTitle.Location = new System.Drawing.Point(18, 16);
            this.lblTableTitle.Text = "Son və Qarşıdakı Qəbullar";

            this.btnQuickAppointment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnQuickAppointment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickAppointment.Location = new System.Drawing.Point(686, 12);
            this.btnQuickAppointment.Size = new System.Drawing.Size(138, 34);
            this.btnQuickAppointment.Text = "+ Yeni Qəbul";

            this.dgvRecent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvRecent.Location = new System.Drawing.Point(18, 56);
            this.dgvRecent.Size = new System.Drawing.Size(806, 334);

            // MainForm (Dock sırası üçün Fill -> Top -> Left ardıcıllığında əlavə edilir)
            this.ClientSize = new System.Drawing.Size(1120, 650);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1120, 680);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HospitalApp — İdarəetmə Paneli";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlUserBox.ResumeLayout(false);
            this.pnlUserBox.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlTableCard.ResumeLayout(false);
            this.pnlTableCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogoAccent;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavPatients;
        private System.Windows.Forms.Button btnNavDoctors;
        private System.Windows.Forms.Button btnNavAppointments;
        private System.Windows.Forms.Panel pnlUserBox;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderLine;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Panel pnlCard1Bar;
        private System.Windows.Forms.Label lblCard1Title;
        private System.Windows.Forms.Label lblKpiPatients;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Panel pnlCard2Bar;
        private System.Windows.Forms.Label lblCard2Title;
        private System.Windows.Forms.Label lblKpiDoctors;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Panel pnlCard3Bar;
        private System.Windows.Forms.Label lblCard3Title;
        private System.Windows.Forms.Label lblKpiToday;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Panel pnlCard4Bar;
        private System.Windows.Forms.Label lblCard4Title;
        private System.Windows.Forms.Label lblKpiRevenue;
        private System.Windows.Forms.Panel pnlTableCard;
        private System.Windows.Forms.Label lblTableTitle;
        private System.Windows.Forms.Button btnQuickAppointment;
        private System.Windows.Forms.DataGridView dgvRecent;
    }
}