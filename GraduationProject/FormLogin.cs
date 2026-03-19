using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;



namespace GraduationProject
{
    public partial class FormLogin : Form
    {

        // I defined the connection string at class level
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=NPRS;Integrated Security=True";
       
        
        public FormLogin()
        {
            InitializeComponent();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Block empty entries
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Enter username and password.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(1) FROM Users WHERE Username=@username AND PasswordHash=@password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password); 

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count == 1)
                        {
                            // If login is successful, switch to the main form
                            FormMain mainForm = new FormMain();
                            mainForm.Show();
                            this.Hide(); // Hide login form
                        }
                        else
                        {
                            MessageBox.Show("The username or password is incorrect.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection error: " + ex.Message);
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton1_Click_1(object sender, EventArgs e)
        {
            FormAdminLogin mainForm = new FormAdminLogin();
            mainForm.Show();    
        }
    }
}
