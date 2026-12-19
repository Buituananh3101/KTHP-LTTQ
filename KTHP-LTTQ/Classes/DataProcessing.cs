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
        string strConnect = "Data Source=localhost\\SQLEXPRESS; Database=LTTQ_De13_QLChuyenBay; Integrated Security=true";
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
        public static decimal TinhGiaTri(int ve, decimal gia, int ghe)
        {
            decimal dt = ve * gia;
            if (ghe>0 && (decimal)ve / ghe>=0.9m) dt = dt * 1.05m;
            return dt;
        }

        // Danh sách sách (JOIN lấy tên thể loại) + cột "GiaTri" tính bằng TinhGiaTri
        // maTL = "" -> tất cả; có mã -> chỉ sách thuộc thể loại đó
        // >>> SỬA 3: câu SELECT/JOIN, tên cột, và các tham số của hàm tính
        public DataTable Read(string ma = "")
        {
            string sql = @"select 
	                        MaCB,
	                        TenHang,
	                        NoiDi,
	                        NoiDen,
	                        NgayBay,
	                        SoGhe,
	                        SoVeDaBan,
	                        GiaVe
                        from ChuyenBay c join HangHangKhong h on c.MaHang=h.MaHang";
            DataTable dt;
            if (ma == "") dt = ReadData(sql + " ORDER BY MaCB");
            else          dt = ReadData(sql + " WHERE h.MaHang = @ma ORDER BY c.MaCB", new SqlParameter("@ma", ma));

            dt.Columns.Add("GiaTri", typeof(decimal));
            foreach (DataRow r in dt.Rows)
                r["GiaTri"] = TinhGiaTri(Convert.ToInt32(r["SoVeDaBan"]),
                                         Convert.ToDecimal(r["GiaVe"]),
                                         Convert.ToInt32(r["SoGhe"])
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
            string[] cot = { "MaCB", "TenHang", "NoiDi", "NoiDen", "NgayBay", "SoGhe", "SoVeDaBan", "GiaVe", "GiaTri" };
            string[] tieuDe = { "Mã CB", "Hãng", "Nơi đi", "Nơi đến", "Ngày bay", "Số ghế", "Vé đã bán", "Giá vé", "Doanh thu" };
            string[] cotTien = { "GiaVe", "GiaTri" };

            for (int i = 0; i < cot.Length; i++) dgv.Columns[cot[i]].HeaderText = tieuDe[i];

            dgv.Columns["NgayBay"].DefaultCellStyle.Format = "dd/MM/yyyy";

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