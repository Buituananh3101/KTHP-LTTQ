using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KTHP_LTTQ.Classes
{
    internal class DataProcessing
    {
        // >>> SỬA 1: tên CSDL của đề
        string strConnect = "Data Source=localhost\\SQLEXPRESS; Database=LTTQ_De04_QLThuVien; Integrated Security=true";
        SqlConnection sqlConnection = null;

        void openConnect()
        {
            sqlConnection = new SqlConnection(strConnect);
            if (sqlConnection.State != ConnectionState.Open)
            {
                sqlConnection.Open();
            }
        }

        void closeConnect()
        {
            if (sqlConnection.State != ConnectionState.Closed)
            {
                sqlConnection.Close();
                sqlConnection.Dispose();
            }
        }

        // Đọc dữ liệu, có thể truyền SqlParameter (không truyền cũng được)   [GIỮ NGUYÊN giữa các đề]
        public DataTable ReadData(string sqlSelect, params SqlParameter[] parameters)
        {
            openConnect();

            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlSelect, sqlConnection);
            dataAdapter.SelectCommand.Parameters.AddRange(parameters);
            DataTable tblMatHang = new DataTable();
            dataAdapter.Fill(tblMatHang);

            closeConnect();

            return tblMatHang;
        }

        // Thêm / sửa / xóa, có thể truyền SqlParameter (không truyền cũng được)   [GIỮ NGUYÊN giữa các đề]
        public void ChangeData(string sql, params SqlParameter[] parameters)
        {
            openConnect();

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.Connection = sqlConnection;
            sqlcomm.CommandText = sql;
            sqlcomm.Parameters.AddRange(parameters);
            sqlcomm.ExecuteNonQuery();

            closeConnect();
        }

        // ===== 3.1 Phương thức tính "Giá trị" (không lưu trong CSDL) =====
        // >>> SỬA 2: công thức của đề
        public static decimal TinhGiaTri(int soLuong, decimal donGia)
        {
            decimal giaTri = soLuong * donGia;
            if (soLuong > 10) giaTri = giaTri * 0.95m;  
            return giaTri;
        }

        // Danh sách sách (JOIN lấy tên thể loại) + cột "GiaTri" tính bằng TinhGiaTri
        // maTL = "" -> tất cả; có mã -> chỉ sách thuộc thể loại đó
        // >>> SỬA 3: câu SELECT/JOIN, tên cột, và các tham số của hàm tính
        public DataTable Read(string ma = "")
        {
            string sql = @"SELECT 
                                MaSP, 
                                TenSP, 
                                TenLoai,
                                DonViTinh, 
                                SoLuongTon, 
                                GiaBan, 
                                NgayNhap
                           FROM LoaiSP l join SanPham s on l.MaLoai=s.MaLoai";
            DataTable dt;
            if (ma == "") dt = ReadData(sql + " ORDER BY MaSP");
            else          dt = ReadData(sql + " WHERE s.MaLoai = @loai ORDER BY s.MaSP", new SqlParameter("@loai", ma));

            dt.Columns.Add("GiaTri", typeof(decimal));
            foreach (DataRow r in dt.Rows)
                r["GiaTri"] = TinhGiaTri(Convert.ToInt32(r["SoLuongTon"]),
                                         Convert.ToDecimal(r["GiaBan"])
                                         );
            return dt;
        }

        // ===== 3.2 Định dạng DataGridView: tiêu đề cột, cột tiền có dấu phân cách hàng nghìn, căn phải =====
        // >>> SỬA 4: tên cột, tiêu đề, và danh sách cột tiền
        public static void DinhDangBang(DataGridView dgv)
        {
            string[] cot = { "MaSP", "TenSP", "TenLoai", "DonViTinh", "SoLuongTon", "GiaBan", "NgayNhap", "GiaTri" };
            string[] tieuDe = { "Mã SP", "Tên sản phẩm", "Loại SP", "ĐVT", "SL tồn", "Giá bán", "Ngày nhập", "Giá trị tồn" };
            string[] cotTien = { "GiaBan", "GiaTri" };

            for (int i = 0; i < cot.Length; i++) dgv.Columns[cot[i]].HeaderText = tieuDe[i];

            dgv.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy";

            foreach (string c in cotTien)
            {
                DataGridViewCellStyle st = dgv.Columns[c].DefaultCellStyle;
                st.Format = "N0";                                        // 1.800.000
                st.FormatProvider = new CultureInfo("vi-VN");
                st.Alignment = DataGridViewContentAlignment.MiddleRight; // căn phải
            }

        }
    }
}