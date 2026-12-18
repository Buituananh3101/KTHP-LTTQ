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
        string strConnect = "Data Source=localhost\\SQLEXPRESS; Database=LTTQ_De02_QLSinhVien; Integrated Security=true";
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

        // ===== 3.1 Phương thức tính "Học bổng" (không lưu trong CSDL) =====
        public static int TinhHocBong(double diemTB, int soTinChi)
        {
            if (soTinChi < 60) return 0;          // dưới 60 tín chỉ: không được xét
            if (diemTB >= 8.5) return 5000000;
            if (diemTB >= 8.0) return 3000000;
            return 0;
        }

        // Danh sách sinh viên (JOIN lấy tên lớp) + cột "HocBong" tính bằng TinhHocBong
        // maLop = "" -> tất cả sinh viên; có mã lớp -> chỉ sinh viên của lớp đó
        public DataTable ReadSinhVien(string maLop = "")
        {
            string sql = @"SELECT MaSV, 
                                  HoTen,
                                  CASE WHEN GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinh,
                                  NgaySinh, 
                                  TenLop, 
                                  DiemTB, 
                                  SoTinChi
                           FROM SinhVien s JOIN Lop l ON s.MaLop = l.MaLop";
            DataTable dt;
            if (maLop == "") dt = ReadData(sql + " ORDER BY MaSV");
            else             dt = ReadData(sql + " WHERE s.MaLop = @lop ORDER BY MaSV", new SqlParameter("@lop", maLop));

            dt.Columns.Add("HocBong", typeof(int));
            foreach (DataRow r in dt.Rows)
                r["HocBong"] = TinhHocBong(Convert.ToDouble(r["DiemTB"]), Convert.ToInt32(r["SoTinChi"]));
            return dt;
        }

        // ===== 3.2 Định dạng DataGridView: tiêu đề cột, cột "Học bổng" có dấu phân cách hàng nghìn, căn phải =====
        public static void DinhDangBang(DataGridView dgv)
        {
            string[] cot = { "MaSV", "HoTen", "GioiTinh", "NgaySinh", "TenLop", "DiemTB", "SoTinChi", "HocBong" };
            string[] tieuDe = { "Mã SV", "Họ tên", "Giới tính", "Ngày sinh", "Lớp", "Điểm TB", "Số tín chỉ", "Học bổng" };
            for (int i = 0; i < cot.Length; i++) dgv.Columns[cot[i]].HeaderText = tieuDe[i];

            dgv.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";

            DataGridViewCellStyle st = dgv.Columns["HocBong"].DefaultCellStyle;
            st.Format = "N0";                                        // 3.000.000
            st.Alignment = DataGridViewContentAlignment.MiddleRight; // căn phải
        }
    }
}
