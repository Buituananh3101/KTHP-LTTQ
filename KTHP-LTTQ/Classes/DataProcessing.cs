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
        string strConnect = "Data Source=localhost\\SQLEXPRESS; Database=LTTQ_De03_QLThuVien; Integrated Security=true";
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
        public static decimal TinhGiaTri(int soLuong, decimal donGia, int namXB)
        {
            decimal giaTri = soLuong * donGia;
            if (namXB < 2020) giaTri = giaTri * 0.8m;   // XB trước 2020: khấu hao, còn 80%
            return giaTri;
        }

        // Danh sách sách (JOIN lấy tên thể loại) + cột "GiaTri" tính bằng TinhGiaTri
        // maTL = "" -> tất cả; có mã -> chỉ sách thuộc thể loại đó
        // >>> SỬA 3: câu SELECT/JOIN, tên cột, và các tham số của hàm tính
        public DataTable ReadSach(string maTL = "")
        {
            string sql = @"SELECT 
                                MaSach, 
                                TenSach, 
                                TacGia, 
                                NamXB, 
                                TenTL, 
                                SoLuong, 
                                DonGia
                           FROM Sach s JOIN TheLoai t ON s.MaTL = t.MaTL";
            DataTable dt;
            if (maTL == "") dt = ReadData(sql + " ORDER BY MaSach");
            else            dt = ReadData(sql + " WHERE s.MaTL = @tl ORDER BY MaSach", new SqlParameter("@tl", maTL));

            dt.Columns.Add("GiaTri", typeof(decimal));
            foreach (DataRow r in dt.Rows)
                r["GiaTri"] = TinhGiaTri(Convert.ToInt32(r["SoLuong"]),
                                         Convert.ToDecimal(r["DonGia"]),
                                         Convert.ToInt32(r["NamXB"]));
            return dt;
        }

        // ===== 3.2 Định dạng DataGridView: tiêu đề cột, cột tiền có dấu phân cách hàng nghìn, căn phải =====
        // >>> SỬA 4: tên cột, tiêu đề, và danh sách cột tiền
        public static void DinhDangBang(DataGridView dgv)
        {
            string[] cot = { "MaSach", "TenSach", "TacGia", "NamXB", "TenTL", "SoLuong", "DonGia", "GiaTri" };
            string[] tieuDe = { "Mã sách", "Tên sách", "Tác giả", "Năm XB", "Thể loại", "Số lượng", "Đơn giá", "Giá trị" };
            string[] cotTien = { "DonGia", "GiaTri" };

            for (int i = 0; i < cot.Length; i++) dgv.Columns[cot[i]].HeaderText = tieuDe[i];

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