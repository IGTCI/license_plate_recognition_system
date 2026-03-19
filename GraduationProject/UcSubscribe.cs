using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GraduationProject
{
    public partial class UcSubscribe : UserControl
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=NPRS;Integrated Security=True";


        //Abonenin kaydolduğu tarihte abonelik ücretini listede gösterebilmek için fonksiyon
        private decimal GetCurrentSubscriptionFee()
        { 
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Amount FROM ParkingRates WHERE RateType = 'Subscription'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        return Convert.ToDecimal(result); // Güncel abonelik ücretini döndür
                    }
                    else
                    {
                        return 0; // Eğer bir ücret bulunamazsa 0 döndür
                    }
                }
            }
        }

        public UcSubscribe()
        {
            InitializeComponent();
            this.Load += UcSubscribe_Load;  // Binding the Load event
        }

        private void UcSubscribe_Load(object sender, EventArgs e)
        {
            LoadSubscribers();
        }

        private void LoadSubscribers()
        {

            // abone bilgilerini ve plakaları datagridde birlikte göstermek için
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            SELECT 
                s.SubscriberId,
                s.NationalID,
                s.FirstName,
                s.LastName,
                s.PhoneNumber,
                s.VehicleGroup,
                s.VehicleLimit,
                s.RegistrationDate,
                s.ExpirationDate,
                s.SubscriptionFee,
                STRING_AGG(sp.PlateNumber, ', ') AS PlateNumbers
            FROM Subscribers s
            LEFT JOIN SubscriberPlates sp ON s.SubscriberId = sp.SubscriberId
            GROUP BY 
                s.SubscriberId,
                s.NationalID,
                s.FirstName,
                s.LastName,
                s.PhoneNumber,
                s.VehicleGroup,
                s.VehicleLimit,
                s.RegistrationDate,
                s.ExpirationDate,
                s.SubscriptionFee;";

                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridViewSubscribers.DataSource = dt;
                }
            }
        }

        private void dataGridViewSubscribers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            // When a row is clicked, it moves related information to textbox and combobox
            

                if (dataGridViewSubscribers.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dataGridViewSubscribers.Rows[e.RowIndex];

                    txtNationalID.Text = dataGridViewSubscribers.SelectedRows[0].Cells["NationalID"].Value.ToString();
                    txtFirstName.Text = dataGridViewSubscribers.SelectedRows[0].Cells["FirstName"].Value.ToString();
                    txtLastName.Text = dataGridViewSubscribers.SelectedRows[0].Cells["LastName"].Value.ToString();
                    txtPhoneNumber.Text = dataGridViewSubscribers.SelectedRows[0].Cells["PhoneNumber"].Value.ToString();
                    cmbVehicleGroup.Text = dataGridViewSubscribers.SelectedRows[0].Cells["VehicleGroup"].Value.ToString();
                    txtVehicleLimit.Text = dataGridViewSubscribers.SelectedRows[0].Cells["VehicleLimit"].Value.ToString();
                    dtpRegistrationDate.Value = Convert.ToDateTime(dataGridViewSubscribers.SelectedRows[0].Cells["RegistrationDate"].Value);
                    dtpExpirationDate.Value = Convert.ToDateTime(dataGridViewSubscribers.SelectedRows[0].Cells["ExpirationDate"].Value);
                    txtPlateNumbers.Text = dataGridViewSubscribers.SelectedRows[0].Cells["PlateNumbers"].Value.ToString(); // Plakaları yükle
                }
            
        }
       

        private void btnLogin_Click(object sender, EventArgs e)
        {
            decimal subscriptionFee = GetCurrentSubscriptionFee(); // Adminin belirlediği güncel ücreti al

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Subscribers 
                         (NationalID, FirstName, LastName, PhoneNumber, VehicleGroup, VehicleLimit, RegistrationDate, ExpirationDate, SubscriptionFee) 
                         VALUES 
                         (@NationalID, @FirstName, @LastName, @PhoneNumber, @VehicleGroup, @VehicleLimit, @RegistrationDate, @ExpirationDate, @SubscriptionFee)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NationalID", txtNationalID.Text);
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
                    cmd.Parameters.AddWithValue("@VehicleGroup", cmbVehicleGroup.Text);
                    cmd.Parameters.AddWithValue("@VehicleLimit", txtVehicleLimit.Text);
                    cmd.Parameters.AddWithValue("@RegistrationDate", dtpRegistrationDate.Value);
                    cmd.Parameters.AddWithValue("@ExpirationDate", dtpExpirationDate.Value);
                    cmd.Parameters.AddWithValue("@SubscriptionFee", subscriptionFee); // Güncel ücreti kaydet

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Abone başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadSubscribers(); // Listeyi güncelle
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //Deletes the relevant subscriber information when the Delete button is pressed

            if (MessageBox.Show("Are you sure you want to delete this subscriber?", "Deletion Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Subscribers WHERE NationalID=@NationalID";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@NationalID", txtNationalID.Text);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Subscriber deleted successfully.");
                    LoadSubscribers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during deletion: " + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Updates the relevant subscriber information when the Update button is pressed 
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Subscribers SET FirstName=@FirstName, LastName=@LastName, PhoneNumber=@PhoneNumber, VehicleGroup=@VehicleGroup, " +
                                   "VehicleLimit=@VehicleLimit, RegistrationDate=@RegistrationDate, ExpirationDate=@ExpirationDate WHERE NationalID=@NationalID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@NationalID", txtNationalID.Text);
                        cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                        cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                        cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
                        cmd.Parameters.AddWithValue("@VehicleGroup", cmbVehicleGroup.Text);
                        cmd.Parameters.AddWithValue("@VehicleLimit", txtVehicleLimit.Text);
                        cmd.Parameters.AddWithValue("@RegistrationDate", dtpRegistrationDate.Value);
                        cmd.Parameters.AddWithValue("@ExpirationDate", dtpExpirationDate.Value);

                        cmd.ExecuteNonQuery();
                    }
                }
                //
                MessageBox.Show("Subscriber successfully updated.");
                LoadSubscribers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during update: " + ex.Message);
            }
        }
    }
}
