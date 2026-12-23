using System;
using System.Windows.Forms;

namespace HospitalApp.UI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        break;

                    using (MainForm main = new MainForm(login.LoggedInUser))
                    {
                        DialogResult result = main.ShowDialog();
                        if (result != DialogResult.Retry)
                            break;
                    }
                }
            }
        }
    }
}