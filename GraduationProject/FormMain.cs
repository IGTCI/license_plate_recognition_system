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
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();


        }
        private void ShowUserControl(UserControl uc)
        {
            // Clears old controls in panelContainer
            PContainer.Controls.Clear();

            // Adds the new UserControl
            uc.Dock = DockStyle.Fill;
            PContainer.Controls.Add(uc);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            // Deletes the top bar
            this.FormBorderStyle = FormBorderStyle.None;

            // Shows the Home page when the application is first opened
            ShowUserControl(new ucHome());


        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            //Closes the Application
            Application.Exit();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowUserControl(new ucHome());
        }

        private void btnSubscribes_Click(object sender, EventArgs e)
        {
            ShowUserControl(new UcSubscribe());
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            ShowUserControl(new UcQuery());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            
        }

        private void btnCams_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Logout Confirmation",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Open the login screen and close the current form
                FormLogin loginForm = new FormLogin();
                loginForm.Show();
                this.Close();
            }
        }
    }
}
