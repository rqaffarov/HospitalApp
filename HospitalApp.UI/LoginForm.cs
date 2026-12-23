using System;
using System.Windows.Forms;
using HospitalApp.Business;
using HospitalApp.Entities;

namespace HospitalApp.UI
{
    public partial class LoginForm : Form
    {
        private AuthService _authService = new AuthService();

        public User LoggedInUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            UiStyle.StyleButton(btnLogin, UiStyle.PrimaryTeal, System.Drawing.Color.White);

            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            };

            btnLogin.Click += BtnLogin_Click;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            try
            {
                User user = _authService.Login(txtUsername.Text, txtPassword.Text);
                LoggedInUser = user;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }
    }
}