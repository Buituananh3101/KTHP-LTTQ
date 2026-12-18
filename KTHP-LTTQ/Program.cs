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
            Application.Run(new frmQuanDonHang());
        }
    }
}

//-- >>> SỬA 0(làm đầu tiên): viết lại cả file theo đề (tên CSDL, bảng, cột, dữ liệu mẫu)
//-- ===== 2.1 Tạo CSDL QLThuVien gồm 2 bảng TheLoai và Sach =====
//CREATE DATABASE LTTQ_De04_QLThuVien
//GO
//USE LTTQ_De04_QLThuVien
//GO
//CREATE TABLE LoaiSP (
//    MaLoai nvarchar(10) PRIMARY KEY,                 -- khóa chính
//    TenLoai nvarchar(100)
//)
//CREATE TABLE SanPham (
//    MaSP nvarchar(10) PRIMARY KEY,               -- khóa chính
//    TenSP nvarchar(100),
//    MaLoai nvarchar(10) REFERENCES LoaiSP(MaLoai),
//    DonViTinh nvarchar(20),
//    SoLuongTon int ,    -- khóa ngoại
//    GiaBan decimal(18,0),
//    NgayNhap date
//)

//-- ===== 2.2 Nhập dữ liệu: 2 bản ghi TheLoai, 3 bản ghi Sach =====
//INSERT INTO LoaiSP VALUES (N'TV', N'Tivi'), (N'TL', N'Tủ lạnh')
//INSERT INTO SanPham VALUES
//(N'SP001', N'Smart Tivi 55 inch', N'TV', N'Chiếc', 12, 12500000, '20261005'),
//(N'SP002', N'Tivi 43 inch', N'TV', N'Chiếc', 3, 7900000, '20260912'),
//(N'SP003', N'Tủ lạnh Inverter 320L', N'TL', N'Chiếc', 8, 9800000, '20261020')