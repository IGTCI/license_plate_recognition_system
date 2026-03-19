# 🚗 License Plate Recognition System (NPRS)

A comprehensive desktop application designed for parking lot management. It automates vehicle entry and exit processes by using IP cameras for real-time video streaming, Computer Vision for vehicle detection, and OCR for license plate recognition.

## 🌟 Key Features

- **Real-Time Video Streaming**: Integrates directly with IP CCTV Cameras via RTSP protocols.
- **Vehicle Detection**: Uses `Emgu.CV` and `haarcascade_car.xml` to accurately detect vehicles appearing in the camera frame.
- **Optical Character Recognition (OCR)**: Integrates `Tesseract.Net.SDK` to extract and read characters from the detected license plates.
- **Automated Logging**: Automatically registers vehicle entry records (Plate Number & Entry Time) into a SQL Server database.
- **Fee Calculation**: Calculates parking duration and computes dynamic parking fees according to rates defined in the database upon vehicle exit.
- **Admin Dashboard**: Secure login system with an admin panel to manage records and system configurations.

## 🛠️ Technologies Used

| Technology | Usage |
|---|---|
| **C# (.NET Framework)** | Core programming language and framework |
| **Windows Forms** | User Interface (UI) |
| **Emgu.CV (OpenCV wrapper)** | Image processing and vehicle detection (Haarcascade) |
| **Tesseract OCR** | Optical Character Recognition for reading license plates |
| **AForge.Video / OpenCvSharp** | Camera handling and video processing |
| **SQL Server** | Relational database for parking records and rates |

## 📁 System Architecture / Workflow

1. **Entry Camera**: Captures frames continuously. When a car is detected using Haarcascade, it captures the image.
2. **OCR Engine**: Tesseract extracts the text from the plate image.
3. **Database Logging**: The plate string and timestamp are inserted into the `ParkingRecords` table.
4. **Exit Camera**: Captures the exiting vehicle and reads the plate. 
5. **Fee Calculation**: Retrieves the entry time, calculates total hours spent, multiplies by the hourly rate from `ParkingRates`, and displays the fee.

## 🚀 Setup & Installation

### Requirements
- **Visual Studio 2019/2022**
- **SQL Server Express / Developer**
- Installed NuGet packages (Emgu.CV, Tesseract, AForge, etc.)

### Database Configuration
1. Create a database named `NPRS` in your local SQL Server.
2. Ensure you have the tables `ParkingRecords` and `ParkingRates` configured.
3. Update the connection string found in `ucHome.cs` and related database configuration files according to your local SQL instance. Example:
   ```csharp
   private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=NPRS;Integrated Security=True";
   ```

### Camera Configuration
Update the `rtsp://` URLs matching your IP camera network addresses and credentials inside `ucHome.cs`.

## 👤 Author

**Göktuğ Talha Coşkunsoy**  
Computer Engineering Student — Istanbul, Turkey