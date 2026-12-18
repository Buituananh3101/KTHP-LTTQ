using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using KTHP_LTTQ.Classes;

namespace KTHP_LTTQ
{
    // ===== CÂU 4: Form 2 - frmThongKe =====
    // 4.1 ComboBox "Thể loại" có mục "Tất cả" ở đầu, chọn sẵn; DataGridView hiển thị toàn bộ -> frmThongKe_Load
    // 4.2 Nút Tìm kiếm (Alt+T) -> btimkiem_Click
    // 4.3 Thống kê số sách + tổng giá trị; nút Đóng (Alt+N) -> HienThi, bdong_Click
    // ===== CÂU 5: Báo cáo (xuất PDF) - xem BaoCao.cs =====
    // 5.1 Nút Xuất báo cáo (Alt+X): kiểm tra dữ liệu, tiêu đề, ngày lập, tên thể loại -> bxuat_Click
    // 5.2 Bảng dữ liệu + dòng TỔNG CỘNG -> BaoCao.InTrang
    // 5.3 Xuất ra file PDF -> BaoCao.XemVaXuatPdf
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
            // Yêu cầu chung: phím tắt bằng ký tự &
            btimkiem.Text = "&Tìm kiếm";        // Alt+T
            bxuat.Text = "&Xuất báo cáo";       // Alt+X
            bdong.Text = "Đó&ng";               // Alt+N

            // >>> SỬA 11: nguồn ComboBox (bảng TheLoai, cột MaTL, TenTL) - giống SỬA 5 ở Form 1
            // 4.1 ComboBox: thêm mục "Tất cả" ở đầu danh sách và chọn sẵn
            DataTable dtTL = db.ReadData("SELECT * FROM LoaiSP");
            DataRow tatCa = dtTL.NewRow();
            tatCa["MaLoai"] = "";
            tatCa["TenLoai"] = "Tất cả";
            dtTL.Rows.InsertAt(tatCa, 0);

            cbtl.DisplayMember = "TenLoai";
            cbtl.ValueMember = "MaLoai";
            cbtl.DataSource = dtTL;
            cbtl.SelectedIndex = 0;

            // 4.1 DataGridView hiển thị toàn bộ sách
            HienThi("");
        }

        // Nạp DataGridView theo mã thể loại ("" = tất cả), đồng thời cập nhật thống kê
        // Trả về số dòng tìm được
        int HienThi(string ma)
        {
            // >>> SỬA 12: tên hàm ReadSach (SỬA 3), cột "GiaTri" cần cộng tổng, và chữ "Số sách" / "Tổng giá trị" ở dưới
            DataTable dt = db.Read(ma);
            dgv.DataSource = dt;
            DataProcessing.DinhDangBang(dgv);   // 3.2 cột Giá trị cũng có ở Form 2

            // 4.3 Thống kê theo kết quả đang hiển thị: số sách + tổng giá trị
            decimal tong = 0;
            foreach (DataRow r in dt.Rows) tong += (decimal)r["GiaTri"];
            lsosv.Text = "Số sản phẩm: " + dt.Rows.Count;
            ltonghb.Text = "Tổng giá trị tồn: " + tong.ToString("N0", vn);

            return dt.Rows.Count;
        }

        // ---------- 4.2 Nút Tìm kiếm (Alt+T) ----------
        private void btimkiem_Click(object sender, EventArgs e)
        {
            string maTL = cbtl.SelectedValue == null ? "" : cbtl.SelectedValue.ToString();
            theLoaiDangLoc = cbtl.Text;

            // hiển thị các sách thuộc thể loại đã chọn
            if (HienThi(maTL) == 0)
                MessageBox.Show("Không tìm thấy dữ liệu");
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
            {
                MessageBox.Show("Không có dữ liệu để xuất báo cáo!");
                return;
            }

            // >>> SỬA 13: khối cấu hình báo cáo (tiêu đề, tên cột, tiêu đề cột, độ rộng, cột tiền, cột tổng)
            BaoCao bc = new BaoCao();
            bc.TieuDeTrai = "CỬA HÀNG ĐIỆN MÁY MINH KHANG";
            bc.TieuDe = "BÁO CÁO GIÁ TRỊ TỒN KHO";
            bc.DongLoc = "Loại SP: " + theLoaiDangLoc;
            bc.Dt = dt;
            bc.Cot = new string[] { "MaSP", "TenSP", "DonViTinh", "SoLuongTon", "GiaBan", "NgayNhap", "GiaTri" };
            bc.TieuDeCot = new string[] { "Mã SP", "Tên sản phẩm", "ĐVT", "SL tồn", "Giá bán", "Ngày nhập", "Giá trị tồn" };
            bc.RongCot = new float[] { 60, 140, 105, 50, 55, 70, 85 };
            bc.CotSo = new string[] { "GiaBan", "GiaTri" };
            bc.CotTong = "GiaTri";

            bc.XemVaXuatPdf();
        }
    }
}