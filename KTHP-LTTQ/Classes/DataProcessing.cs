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
        string strConnect = "Data Source=localhost\\SQLEXPRESS; Database=LTTQ_De05_QLDonHang; Integrated Security=true";
        SqlConnection sqlConnection = null;

        void openConnect() { sqlConnection = new SqlConnection(strConnect); if (sqlConnection.State != ConnectionState.Open) sqlConnection.Open(); }
        void closeConnect() { if (sqlConnection.State != ConnectionState.Closed) { sqlConnection.Close(); sqlConnection.Dispose(); } }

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
            if (giaTri >= 2000000m) giaTri = giaTri * 0.95m;  
            return giaTri*1.1m;
        }

        // Danh sách sách (JOIN lấy tên thể loại) + cột "GiaTri" tính bằng TinhGiaTri
        // maTL = "" -> tất cả; có mã -> chỉ sách thuộc thể loại đó
        // >>> SỬA 3: câu SELECT/JOIN, tên cột, và các tham số của hàm tính
        public DataTable Read(string ma = "")
        {
            string sql = @"SELECT 
                            SoDH, 
                            NgayDat, 
                            TenKH, 
                            TenHang, 
                            SoLuong, 
                            DonGia, 
                            DaThanhToan
                        FROM KhachHang k JOIN DonHang d ON k.MaKH = d.MaKH";
            DataTable dt;
            if (ma == "") dt = ReadData(sql + " ORDER BY SoDH");
            else          dt = ReadData(sql + " WHERE k.MaKH = @ma ORDER BY d.SoDH", new SqlParameter("@ma", ma));

            dt.Columns.Add("GiaTri", typeof(decimal));
            foreach (DataRow r in dt.Rows)
                r["GiaTri"] = TinhGiaTri(Convert.ToInt32(r["SoLuong"]),
                                         Convert.ToDecimal(r["DonGia"])
                                         );
            return dt;
        }

        // ===== 3.2 Định dạng DataGridView: tiêu đề cột, cột tiền có dấu phân cách hàng nghìn, căn phải =====
        // >>> SỬA 4: tên cột, tiêu đề, và danh sách cột tiền
        public static void DinhDangBang(DataGridView dgv)
        {
            string[] cot = { "SoDH", "NgayDat", "TenKH", "TenHang", "SoLuong", "DonGia", "DaThanhToan", "GiaTri" };
            string[] tieuDe = { "Số ĐH", "Ngày đặt", "Khách hàng", "Tên hàng", "Số lượng", "Đơn giá", "Đã TT", "Thành tiền" };
            string[] cotTien = { "DonGia", "GiaTri" };

            for (int i = 0; i < cot.Length; i++) dgv.Columns[cot[i]].HeaderText = tieuDe[i];

            dgv.Columns["NgayDat"].DefaultCellStyle.Format = "dd/MM/yyyy";

            foreach (string c in cotTien)
            {
                DataGridViewCellStyle st = dgv.Columns[c].DefaultCellStyle;
                st.Format = "N0";                                        // 1.800.000
                st.FormatProvider = new CultureInfo("vi-VN");
                st.Alignment = DataGridViewContentAlignment.MiddleRight; // căn phải
            }

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f);
        }
    }
}