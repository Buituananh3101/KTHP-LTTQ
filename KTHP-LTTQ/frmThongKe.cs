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
            DataTable dt = db.ReadData("SELECT * FROM HangHangKhong");
            DataRow tatCa = dt.NewRow();
            tatCa["MaHang"] = "";
            tatCa["TenHang"] = "Tất cả";
            dt.Rows.InsertAt(tatCa, 0);

            cbtl.ValueMember = "MaHang";
            cbtl.DisplayMember = "TenHang";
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
            lsosv.Text = "Số chuyến bay: " + dt.Rows.Count;
            ltonghb.Text = "Tổng doanh thu: " + tong.ToString("N0", vn);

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

            bc.TieuDeTrai = "CẢNG HÀNG KHÔNG QUỐC TẾ NỘI BÀI";
            bc.TieuDe = "BÁO CÁO DOANH THU CHUYẾN BAY";
            bc.DongLoc = "Hãng: " + theLoaiDangLoc;
            bc.Dt = dt;
            bc.Cot = new string[] { "MaCB", "NoiDi", "NoiDen", "NgayBay", "SoGhe", "SoVeDaBan", "GiaTri" };
            bc.TieuDeCot = new string[] { "Mã CB", "Nơi đi", "Nơi đến", "Ngày bay", "Số ghế", "Vé đã bán", "Doanh thu" };
            bc.RongCot = new float[] { 60, 85, 85, 80, 60, 75, 120 };
            bc.CotSo = new string[] { "SoGhe", "SoVeDaBan", "GiaTri" };
            bc.CotTong = "GiaTri";

            bc.XemVaXuatPdf();
        }
    }
}