using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KTHP_LTTQ
{
    internal static class Program
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmQuanLyChuyenBay());
        }
    }
}


//CREATE DATABASE QLBenhVien
//GO
//USE QLBenhVien
//GO
//CREATE TABLE Khoa (
//    MaKhoa nvarchar(10) PRIMARY KEY,
//    TenKhoa nvarchar(100)
//)
//CREATE TABLE BenhNhan (
//    MaBN nvarchar(10) PRIMARY KEY,
//    HoTen nvarchar(50),
//    NamSinh int,
//    MaKhoa nvarchar(10) REFERENCES Khoa(MaKhoa),
//    NgayVao date,
//    NgayRa date,
//    CoBHYT bit
//)

//INSERT INTO Khoa VALUES (N'K01', N'Nội tổng hợp'), (N'K02', N'Ngoại chấn thương')
//INSERT INTO BenhNhan VALUES
//(N'BN0101', N'Đặng Văn Hùng', 1965, N'K01', '20261202', '20261209', 1),
//(N'BN0102', N'Lương Thị Nga', 1978, N'K02', '20261205', '20261215', 1),
//(N'BN0104', N'Cao Văn Dũng', 1990, N'K01', '20261208', '20261220', 0)