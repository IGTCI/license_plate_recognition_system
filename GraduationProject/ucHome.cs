using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Tesseract;

namespace GraduationProject
{
    public partial class ucHome : UserControl
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=NPRS;Integrated Security=True";
        private VideoCapture entryCamera = null; // Entry Camera (IP Camera)
        private VideoCapture exitCamera = null;  // Exit Camera (IP Camera)
        private CascadeClassifier carCascade;
        private System.Windows.Forms.Timer cameraTimer;
        private bool isCapturing = false;
        private DateTime lastCaptureTime = DateTime.MinValue; // Last image capture time
        private TimeSpan captureCooldown = TimeSpan.FromSeconds(5); // Cooldown time before capturing another image after vehicle detection

        public ucHome()
        {
            InitializeComponent();

            // Haarcascade XML File Path
            string cascadePath = System.IO.Path.Combine(Application.StartupPath, "Resources", "haarcascade_car.xml");

            if (System.IO.File.Exists(cascadePath))
            {
                carCascade = new CascadeClassifier(cascadePath);
            }
            else
            {
                MessageBox.Show($"Vehicle detection model not found: {cascadePath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Timer for Managing Camera Captures
            cameraTimer = new System.Windows.Forms.Timer();
            cameraTimer.Interval = 20; // Faster updates, set to 20ms
            cameraTimer.Tick += CameraTimer_Tick;
        }

        private void ucHome_Load(object sender, EventArgs e)
        {
            try
            {
                string entryRtspUrl = "rtsp://admin:admin1234@192.168.1.241:554/cam/realmonitor?channel=1&subtype=0";
                string exitRtspUrl = "rtsp://admin:admin123@192.168.1.108:554/cam/realmonitor?channel=1&subtype=0";

                entryCamera = new VideoCapture(entryRtspUrl);
                if (!entryCamera.IsOpened)
                {
                    MessageBox.Show("Failed to connect to entry camera!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                exitCamera = new VideoCapture(exitRtspUrl);
                if (!exitCamera.IsOpened)
                {
                    MessageBox.Show("Failed to connect to exit camera!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                cameraTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred while opening the camera: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // **Camera Timer Triggered Every 20ms**
        private void CameraTimer_Tick(object sender, EventArgs e)
        {
            if (!isCapturing)
            {
                isCapturing = true;

                CaptureEntryFrame();
                CaptureExitFrame();

                isCapturing = false;
            }
        }

        // **Capture Image from Entry Camera & Detect Vehicle**
        private void CaptureEntryFrame()
        {
            if (entryCamera != null && entryCamera.IsOpened)
            {
                Mat frame = new Mat();
                entryCamera.Read(frame);

                if (!frame.IsEmpty)
                {
                    picCameraEntry.Image = frame.ToBitmap();
                    
                    if (DetectVehicle_Haarcascade(frame) && DateTime.Now - lastCaptureTime > captureCooldown)
                    {
                       // CaptureAndShowPlate(frame);
                        lastCaptureTime = DateTime.Now;
                    }
                }
            }
        }

        // **Capture Image from Exit Camera & Perform OCR**
        private void CaptureExitFrame()
        {
            if (exitCamera != null && exitCamera.IsOpened)
            {
                Mat frame = new Mat();
                exitCamera.Read(frame);

                if (!frame.IsEmpty)
                {
                    picCameraExit.Image = frame.ToBitmap();
                    string detectedPlate = PerformOCR(frame);

                    if (!string.IsNullOrEmpty(detectedPlate))
                    {
                        ProcessExit(detectedPlate);
                    }
                }
            }
        }

        // **Vehicle Detection Using Haarcascade**
        private bool DetectVehicle_Haarcascade(Mat frame)
        {
            using (Mat grayFrame = new Mat())
            {
                CvInvoke.CvtColor(frame, grayFrame, ColorConversion.Bgr2Gray);
                Rectangle[] vehicles = carCascade.DetectMultiScale(grayFrame, 1.1, 5, Size.Empty, Size.Empty);
                return vehicles.Length > 0;
            }
        }
        
        // Vehicle Detected, Capture and Display Image
        private void CaptureAndShowPlate(Mat frame)
        {
            picCapturedImage.Image = frame.ToBitmap();

            string detectedPlate = PerformOCR(frame);
            if (!string.IsNullOrEmpty(detectedPlate))
            {
                SaveEntryRecord(detectedPlate);
            }
        }
        
        // Perform OCR to Read License Plate
        private string PerformOCR(Mat frame)
        {
            using (TesseractEngine engine = new TesseractEngine(@"tessdata", "eng", EngineMode.Default))
            {
                using (Pix pix = PixConverter.ToPix(frame.ToBitmap()))
                {
                    using (Page page = engine.Process(pix))
                    {
                        return page.GetText().Trim();
                    }
                }
            }
        }

        // **Save Vehicle Entry Record to Database**
      private void SaveEntryRecord(string plateNumber)
        {
            plateNumber = plateNumber.Trim();

            // If the plate is "IPC" or too short, do not save it
            if (plateNumber.Length < 4 || plateNumber.ToUpper() == "IPC")
            {
                Console.WriteLine("Invalid license plate detected and not saved: " + plateNumber);
                return; // Skip saving to the database
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO ParkingRecords (PlateNumber, EntryTime) VALUES (@PlateNumber, @EntryTime)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PlateNumber", plateNumber);
                    cmd.Parameters.AddWithValue("@EntryTime", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // **Calculate and Display Fee for Exiting Vehicle**
        private void ProcessExit(string plateNumber)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT EntryTime FROM ParkingRecords WHERE PlateNumber = @PlateNumber ORDER BY EntryTime DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PlateNumber", plateNumber);
                    object entryTimeObj = cmd.ExecuteScalar();

                    if (entryTimeObj != null)
                    {
                        DateTime entryTime = Convert.ToDateTime(entryTimeObj);
                        DateTime exitTime = DateTime.Now;
                        TimeSpan duration = exitTime - entryTime;
                        double totalHours = Math.Ceiling(duration.TotalHours);

                        string rateQuery = "SELECT HourlyRate FROM ParkingRates WHERE Id = 1";
                        using (SqlCommand rateCmd = new SqlCommand(rateQuery, conn))
                        {
                            double hourlyRate = Convert.ToDouble(rateCmd.ExecuteScalar());
                            double totalFee = totalHours * hourlyRate;

                            lblLicensePlate.Text = plateNumber;
                            lblTimeSpent.Text = $"{totalHours} Hours";
                            lblFee.Text = $"{totalFee} TL";
                        }
                    }
                }
            }
        }
    }
}
