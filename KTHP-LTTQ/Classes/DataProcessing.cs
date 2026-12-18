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
        string strConnect = "Data Source=localhost\\SQLEXPRESS; Database=LTTQ_De06_QLBenhVien; Integrated Security=true";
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
        public static decimal TinhGiaTri(DateTime v, DateTime r, bool bh)
        {
            int n = (r.Date - v.Date).Days;
            decimal s = n * 300000m;
            if (bh) s = s * 0.8m;
            return s;
        }

        // Danh sách sách (JOIN lấy tên thể loại) + cột "GiaTri" tính bằng TinhGiaTri
        // maTL = "" -> tất cả; có mã -> chỉ sách thuộc thể loại đó
        // >>> SỬA 3: câu SELECT/JOIN, tên cột, và các tham số của hàm tính
        public DataTable Read(string ma = "")
        {
            string sql = @"select 
                                MaBN,
                                HoTen,
                                NamSinh,
                                TenKhoa,
                                NgayVao,
                                NgayRa,
                                CoBHYT
                          from BenhNhan b join Khoa k on b.MaKhoa=k.MaKhoa k.MaKhoa=b.MaKhoa";
            DataTable dt;
            if (ma == "") dt = ReadData(sql + " ORDER BY MaBN");
            else dt = ReadData(sql + " WHERE k.MaKhoa = @ma ORDER BY d.MaBN", new SqlParameter("@ma", ma));

            dt.Columns.Add("GiaTri", typeof(decimal));
            foreach (DataRow r in dt.Rows)
                r["GiaTri"] = TinhGiaTri((DateTime)r["NgayVao"],
                                         (DateTime)r["NgayRa"],
                                         Convert.ToBoolean(r["CoBHYT"])
                                         );

            //Convert.ToInt32(r["SoLuong"]),
            //Convert.ToDecimal(r["DonGia"]),
            //(DateTime)r["NgayVao"],
            //Convert.ToBoolean(r["CoBHYT"]),

            return dt;
        }

        // ===== 3.2 Định dạng DataGridView: tiêu đề cột, cột tiền có dấu phân cách hàng nghìn, căn phải =====
        // >>> SỬA 4: tên cột, tiêu đề, và danh sách cột tiền
        public static void DinhDangBang(DataGridView dgv)
        {
            string[] cot = { "MaBN", "HoTen", "NamSinh", "TenKhoa", "NgayVao", "NgayRa", "CoBHYT", "GiaTri" };
            string[] tieuDe = { "Mã BN", "Họ tên", "Năm sinh", "Khoa", "Ngày vào viện", "Ngày ra viện", "Có BHYT", "Viện phí" };
            string[] cotTien = { "GiaTri" };

            for (int i = 0; i < cot.Length; i++) dgv.Columns[cot[i]].HeaderText = tieuDe[i];

            dgv.Columns["NgayVao"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgv.Columns["NgayRa"].DefaultCellStyle.Format = "dd/MM/yyyy";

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