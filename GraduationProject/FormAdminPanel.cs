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

namespace GraduationProject
{
    public partial class FormAdminPanel : Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=NPRS;Integrated Security=True";
        
        public FormAdminPanel()
        {
            InitializeComponent();
            LoadUsers(); // List employees
            LoadParkingRates(); // Show fees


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

        private void LoadUsers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT UserId, Username, FullName, CreatedDate FROM Users";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewUsers.DataSource = dt;
            }
        }

        private void LoadParkingRates()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT RateType, Amount FROM ParkingRates";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    if (row["RateType"].ToString() == "Hourly")
                        label6.Text = row["Amount"].ToString() + " TL";
                    else if (row["RateType"].ToString() == "Subscription")
                        label7.Text = row["Amount"].ToString() + " TL";
                }
            }
        }


        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Users (Username, PasswordHash, FullName, CreatedDate) VALUES (@Username, @Password, @FullName, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text); 
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("New user successfully added!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["UserId"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Users SET Username = @Username, PasswordHash = @Password, FullName = @FullName WHERE UserId = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("User successfully updated!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["UserId"].Value);

            DialogResult result = MessageBox.Show("Are you sure you want to delete the selected user?", "Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Users WHERE UserId = @UserId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User successfully deleted!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
        }

        private void dataGridViewUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnUpdateRates_Click(object sender, EventArgs e)
        {
            // to check if the user has entered a value
            if (string.IsNullOrWhiteSpace(gunaTxtHourlyRate.Text))
            {
                MessageBox.Show("Please enter the new hourly rate!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // To convert the value entered by the user to a number
            if (!decimal.TryParse(gunaTxtHourlyRate.Text, out decimal hourlyFee))
            {
                MessageBox.Show("Please enter a valid number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE ParkingRates SET Amount = @Amount WHERE RateType = 'Hourly'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Amount", hourlyFee);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Hourly parking fee updated!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadParkingRates(); // Show updated prices
        }
        

        private void dataGridViewUsers_SelectionChanged(object sender, EventArgs e)
        {
            //Provides the necessary information into the textboxes
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                txtUsername.Text = dataGridViewUsers.SelectedRows[0].Cells["Username"].Value.ToString();
                txtFullName.Text = dataGridViewUsers.SelectedRows[0].Cells["FullName"].Value.ToString();
                // It is generally not recommended to bring the password, but it can be added here if desired.
            }
        }

        private void btnUpdateSubscriptionFee_Click(object sender, EventArgs e)
        {
            // let's check if the user has entered a value
            if (string.IsNullOrWhiteSpace(gunaTxtSubscriptionFee.Text))
            {
                MessageBox.Show("Please enter the new subscription fee!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // To convert the value entered by the user to a number
            if (!decimal.TryParse(gunaTxtSubscriptionFee.Text, out decimal subscriptionFee))
            {
                MessageBox.Show("Please enter a valid number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE ParkingRates SET Amount = @Amount WHERE RateType = 'Subscription'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Amount", subscriptionFee);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Subscription fee successfully updated!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadParkingRates(); // Show updated prices
        }

        private void btnUpdateAdmin_Click(object sender, EventArgs e)
        {
            if (FormAdminLogin.loggedInAdminId <= 0)
            {
                MessageBox.Show("No logged in admin information found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Admins SET Username = @Username, PasswordHash = @Password, FullName = @FullName, Email = @Email, PhoneNumber = @PhoneNumber WHERE ID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", FormAdminLogin.loggedInAdminId);
                    cmd.Parameters.AddWithValue("@Username", txtAdminUsername.Text);
                    cmd.Parameters.AddWithValue("@Password", txtAdminPassword.Text);
                    cmd.Parameters.AddWithValue("@FullName", txtAdminFullName.Text);
                    cmd.Parameters.AddWithValue("@Email", txtAdminEmail.Text);
                    cmd.Parameters.AddWithValue("@PhoneNumber", txtAdminPhone.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Your information has been successfully updated!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void LoadAdminInfo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Username, FullName, Email, PhoneNumber FROM Admins WHERE ID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", FormAdminLogin.loggedInAdminId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtAdminUsername.Text = reader["Username"].ToString();
                            txtAdminFullName.Text = reader["FullName"].ToString();
                            txtAdminEmail.Text = reader["Email"].ToString();
                            txtAdminPhone.Text = reader["PhoneNumber"].ToString();
                        }
                    }
                }
            }
        }

        private void FormAdminPanel_Load(object sender, EventArgs e)
        {
            LoadAdminInfo(); // Load admin information when form opens
        }


    }
}
