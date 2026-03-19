using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace GraduationProject
{
    public partial class FormAdminLogin : Form
    {

        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=NPRS;Integrated Security=True";
        public static int loggedInAdminId = 0; // Giriş yapan adminin ID'sini saklayacak değişken
        public FormAdminLogin()
        {
            InitializeComponent();



            // I used the Region property to round the form
            int cornerRadius = 20; 
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90);
            path.AddArc(this.ClientSize.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90);
            path.AddArc(this.ClientSize.Width - cornerRadius, this.ClientSize.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90);
            path.AddArc(0, this.ClientSize.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90);
            path.CloseFigure();
            this.Region = new Region(path);
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;
            const int HTCLIENT = 0x1;
            const int HTCAPTION = 0x2;

            if (m.Msg == WM_NCHITTEST)
            {
                m.Result = (IntPtr)HTCAPTION; // Makes the form portable
            }
            else
            {
                base.WndProc(ref m);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ID FROM Admins WHERE Username = @Username AND PasswordHash = @Password";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", txtAdminName.Text);
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text); // Eğer hashleme varsa burada işlem yapmalısın.

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        FormAdminLogin.loggedInAdminId = Convert.ToInt32(result); // **Giriş yapan adminin ID'sini kaydet**
                        

                        FormAdminPanel adminPanel = new FormAdminPanel(); // **Admin panelini aç**
                        this.Hide();
                        adminPanel.Show();
                    }
                    else
                    {
                        MessageBox.Show("Geçersiz kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
