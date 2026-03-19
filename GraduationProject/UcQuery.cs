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
    public partial class UcQuery : UserControl
    {

        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=NPRS;Integrated Security=True";
        public UcQuery()
        {
            InitializeComponent();
        }

        private void UcQuery_Load(object sender, EventArgs e)
        {
             
        LoadParkingRecords(); // Sayfa açıldığında verileri yükle
        }

        private void LoadParkingRecords()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT PlateNumber, EntryTime, ExitTime, TotalFee FROM ParkingRecords"; // Sadece giriş saatlerini alıyoruz
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewRecords.DataSource = dt; // Verileri DataGridView'e bağla
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            SELECT * FROM ParkingRecords
            WHERE (@PlateNumber IS NULL OR PlateNumber = @PlateNumber)
            AND (EntryTime BETWEEN @StartDate AND @EndDate)
            ORDER BY EntryTime DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PlateNumber", string.IsNullOrWhiteSpace(txtPlateSearch.Text) ? (object)DBNull.Value : txtPlateSearch.Text);
                    cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value.Date);
                    cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1)); // Günü tamamlamak için

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridViewRecords.DataSource = dt; // Sonuçları DataGridView'e göster
                }
            }
        }
    }
}
