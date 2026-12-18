using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KTHP_LTTQ
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmQuanLySach());
        }
    }
}

//-- >>> SỬA 0(làm đầu tiên): viết lại cả file theo đề (tên CSDL, bảng, cột, dữ liệu mẫu)
//-- ===== 2.1 Tạo CSDL QLThuVien gồm 2 bảng TheLoai và Sach =====
//CREATE DATABASE QLThuVien
//GO
//USE QLThuVien
//GO
//CREATE TABLE TheLoai (
//    MaTL nvarchar(10) PRIMARY KEY,                 -- khóa chính
//    TenTL nvarchar(100)
//)
//CREATE TABLE Sach (
//    MaSach nvarchar(10) PRIMARY KEY,               -- khóa chính
//    TenSach nvarchar(100),
//    TacGia nvarchar(50),
//    NamXB int,
//    MaTL nvarchar(10) REFERENCES TheLoai(MaTL),    -- khóa ngoại
//    SoLuong int,
//    DonGia decimal(18,0)
//)

//-- ===== 2.2 Nhập dữ liệu: 2 bản ghi TheLoai, 3 bản ghi Sach =====
//INSERT INTO TheLoai VALUES (N'CNTT', N'Công nghệ thông tin'), (N'KT', N'Kinh tế')
//INSERT INTO Sach VALUES
//(N'S0001', N'Lập trình C# căn bản', N'Phạm Hữu Khang', 2021, N'CNTT', 15, 120000),
//(N'S0002', N'Cơ sở dữ liệu', N'Đỗ Trung Tuấn', 2019, N'CNTT', 20, 85000),
//(N'S0003', N'Kinh tế vĩ mô', N'Nguyễn Văn Ngọc', 2018, N'KT', 12, 95000)