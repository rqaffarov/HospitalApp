namespace HospitalApp.UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.pnlTopAccent = new System.Windows.Forms.Panel();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrandInfo = new System.Windows.Forms.Label();
            this.lblDemoHint = new System.Windows.Forms.Label();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.lblLoginTitle = new System.Windows.Forms.Label();
            this.lblLoginSub = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pnlBrand.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.SuspendLayout();

            // pnlBrand
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlBrand.Controls.Add(this.lblDemoHint);
            this.pnlBrand.Controls.Add(this.lblBrandInfo);
            this.pnlBrand.Controls.Add(this.lblBrandSub);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Controls.Add(this.pnlTopAccent);
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(320, 440);

            // pnlTopAccent
            this.pnlTopAccent.BackColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.pnlTopAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlTopAccent.Name = "pnlTopAccent";
            this.pnlTopAccent.Size = new System.Drawing.Size(320, 8);

            // lblBrandTitle
            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(34, 85);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Text = "HospitalApp";

            // lblBrandSub
            this.lblBrandSub.AutoSize = true;
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(94, 234, 212);
            this.lblBrandSub.Location = new System.Drawing.Point(38, 136);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Text = "Xəstəxana Qeydiyyat\r\nvə İdarəetmə Sistemi";

            // lblBrandInfo
            this.lblBrandInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBrandInfo.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblBrandInfo.Location = new System.Drawing.Point(38, 220);
            this.lblBrandInfo.Name = "lblBrandInfo";
            this.lblBrandInfo.Size = new System.Drawing.Size(245, 110);
            this.lblBrandInfo.Text = "• Pasiyent və FİN kod uçotu\r\n• Həkim və şöbə idarəetməsi\r\n• Qəbul vaxtı toqquşma nəzarəti\r\n• Talon / Qəbz çapı (.txt)";

            // lblDemoHint
            this.lblDemoHint.AutoSize = true;
            this.lblDemoHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDemoHint.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblDemoHint.Location = new System.Drawing.Point(38, 385);
            this.lblDemoHint.Name = "lblDemoHint";
            this.lblDemoHint.Text = "Giriş: admin / 1234  |  qeydiyyat / 1234";

            // pnlLogin
            this.pnlLogin.BackColor = System.Drawing.Color.White;
            this.pnlLogin.Controls.Add(this.btnLogin);
            this.pnlLogin.Controls.Add(this.lblError);
            this.pnlLogin.Controls.Add(this.chkShowPassword);
            this.pnlLogin.Controls.Add(this.txtPassword);
            this.pnlLogin.Controls.Add(this.lblPassword);
            this.pnlLogin.Controls.Add(this.txtUsername);
            this.pnlLogin.Controls.Add(this.lblUsername);
            this.pnlLogin.Controls.Add(this.lblLoginSub);
            this.pnlLogin.Controls.Add(this.lblLoginTitle);
            this.pnlLogin.Location = new System.Drawing.Point(320, 0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(440, 440);

            // lblLoginTitle
            this.lblLoginTitle.AutoSize = true;
            this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblLoginTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblLoginTitle.Location = new System.Drawing.Point(55, 58);
            this.lblLoginTitle.Name = "lblLoginTitle";
            this.lblLoginTitle.Text = "Sistemə Giriş";

            // lblLoginSub
            this.lblLoginSub.AutoSize = true;
            this.lblLoginSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoginSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLoginSub.Location = new System.Drawing.Point(58, 98);
            this.lblLoginSub.Name = "lblLoginSub";
            this.lblLoginSub.Text = "Davam etmək üçün məlumatlarınızı daxil edin";

            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblUsername.Location = new System.Drawing.Point(58, 145);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Text = "İstifadəçi adı";

            // txtUsername
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsername.Location = new System.Drawing.Point(58, 170);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(320, 27);

            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblPassword.Location = new System.Drawing.Point(58, 218);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Şifrə";

            // txtPassword
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.Location = new System.Drawing.Point(58, 243);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(320, 27);
            this.txtPassword.UseSystemPasswordChar = true;

            // chkShowPassword
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.chkShowPassword.Location = new System.Drawing.Point(58, 280);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Text = "Şifrəni göstər";

            // lblError
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblError.Location = new System.Drawing.Point(58, 310);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(320, 32);
            this.lblError.Text = "";

            // btnLogin
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Location = new System.Drawing.Point(58, 350);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(320, 42);
            this.btnLogin.Text = "Daxil ol";

            // LoginForm
            this.AcceptButton = this.btnLogin;
            this.ClientSize = new System.Drawing.Size(760, 440);
            this.Controls.Add(this.pnlLogin);
            this.Controls.Add(this.pnlBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HospitalApp — Giriş";
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Panel pnlTopAccent;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Label lblBrandInfo;
        private System.Windows.Forms.Label lblDemoHint;
        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Label lblLoginSub;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnLogin;
    }
}