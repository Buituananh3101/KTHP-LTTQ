using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using KTHP_LTTQ.Classes;

namespace KTHP_LTTQ
{
    public partial class frmThongKe : Form
    {
        DataProcessing db = new DataProcessing();
        CultureInfo vn = new CultureInfo("vi-VN");

        string theLoaiDangLoc = "Tất cả";   // tên thể loại đang lọc (dùng cho báo cáo)

        public frmThongKe()
        {
            InitializeComponent();
        }

        // ---------- 4.1 Khi Form hiển thị ----------
        private void frmThongKe_Load(object sender, EventArgs e)
        {
            // phím tắt
            btimkiem.Text = "&Tìm kiếm";     
            bxuat.Text = "&Xuất báo cáo";     
            bdong.Text = "Đó&ng";           

            // >>> SỬA 11: 
            // 4.1 ComboBox: thêm mục "Tất cả" ở đầu danh sách và chọn sẵn
            DataTable dt = db.ReadData("SELECT * FROM Khoa");
            DataRow tatCa = dt.NewRow();
            tatCa["MaKhoa"] = "";
            tatCa["TenKhoa"] = "Tất cả";
            dt.Rows.InsertAt(tatCa, 0);

            cbtl.ValueMember = "MaKhoa";
            cbtl.DisplayMember = "TenKhoa";
            cbtl.DataSource = dt;
            cbtl.SelectedIndex = 0;

            // 4.1 dgv
            HienThi("");
        }

        // Nạp DataGridView theo mã thể loại ("" = tất cả), đồng thời cập nhật thống kê
        // Trả về số dòng tìm được
        int HienThi(string ma)
        {
            
            DataTable dt = db.Read(ma);
            dgv.DataSource = dt;
            DataProcessing.DinhDangBang(dgv);   // 3.2 cột Giá trị cũng có ở Form 2

            // >>> SỬA 12: 
            // 4.3 Thống kê số sách + tổng giá trị
            decimal tong = 0;
            foreach (DataRow r in dt.Rows) tong += (decimal)r["GiaTri"];
            lsosv.Text = "Số bệnh nhân: " + dt.Rows.Count;
            ltonghb.Text = "Tổng viện phí: " + tong.ToString("N0", vn);

            return dt.Rows.Count;
        }

        // ---------- 4.2 Nút Tìm kiếm (Alt+T) ----------
        private void btimkiem_Click(object sender, EventArgs e)
        {
            string maTL = cbtl.SelectedValue == null ? "" : cbtl.SelectedValue.ToString();
            theLoaiDangLoc = cbtl.Text;

            // hiển thị các sách thuộc thể loại đã chọn
            if (HienThi(maTL) == 0) MessageBox.Show("Không tìm thấy dữ liệu");
        }

        // ---------- 4.3 Nút Đóng (Alt+N) ----------
        private void bdong_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ---------- 5.1 Nút Xuất báo cáo (Alt+X) ----------
        private void bxuat_Click(object sender, EventArgs e)
        {
            // 5.1 Không có dữ liệu thì thông báo
            DataTable dt = dgv.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {MessageBox.Show("Không có dữ liệu để xuất báo cáo!");return;}

            // >>> SỬA 13:
            BaoCao bc = new BaoCao();

            bc.TieuDeTrai = "BỆNH VIỆN ĐA KHOA TÂM AN";
            bc.TieuDe = "BẢNG KÊ VIỆN PHÍ NỘI TRÚ";
            bc.DongLoc = "Khoa: " + theLoaiDangLoc;
            bc.Dt = dt;
            bc.Cot = new string[] { "MaBN", "HoTen", "NamSinh", "NgayVao", "NgayRa", "CoBHYT", "GiaTri" };
            bc.TieuDeCot = new string[] { "Mã BN", "Họ tên", "Năm sinh", "Ngày vào viện", "Ngày ra viện", "Có BHYT", "Viện phí" };
            bc.RongCot = new float[] { 55, 130, 55, 85, 85, 65, 85 };
            bc.CotSo = new string[] { "GiaTri" };
            bc.CotTong = "GiaTri";

            bc.XemVaXuatPdf();
        }
    }
}