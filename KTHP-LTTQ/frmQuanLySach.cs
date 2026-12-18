using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using KTHP_LTTQ.Classes;

namespace KTHP_LTTQ
{
    // ===== CÂU 2: Form 1 - frmQuanLySach =====
    // 2.1 Tạo CSDL            -> file QLThuVien.sql
    // 2.2 Nhập dữ liệu mẫu    -> file QLThuVien.sql
    // 2.3 Khi Form hiển thị   -> frmQuanLySach_Load, LoadSach, dgv_CellClick
    // 2.4 Nút Thêm            -> bthem_Click
    // 2.5 Nút Xóa, Thống kê, Thoát -> bxoa_Click, bthongke_Click, bthoat_Click
    // ===== CÂU 3: Giá trị (file DataProcessing.cs) =====
    // 3.1 Phương thức TinhGiaTri
    // 3.2 Cột "Giá trị" trong DataGridView -> ReadSach + DinhDangBang (gọi trong LoadSach)
    public partial class frmQuanLySach : Form
    {
        DataProcessing db = new DataProcessing();

        public frmQuanLySach()
        {
            InitializeComponent();
        }

        // ---------- 2.3 Khi Form hiển thị ----------
        private void frmQuanLySach_Load(object sender, EventArgs e)
        {
            // Yêu cầu chung: gán phím tắt bằng ký tự & trong Text
            bthem.Text = "&Thêm";            // Alt+T
            bxoa.Text = "&Xóa";              // Alt+X
            bthongke.Text = "Thống &kê";     // Alt+K
            bthoat.Text = "T&hoát";          // Alt+H

            // >>> SỬA 5: nguồn dữ liệu ComboBox (tên bảng TheLoai, cột hiển thị TenTL, cột giá trị MaTL)
            // 2.3 ComboBox "Thể loại" lấy dữ liệu từ bảng TheLoai
            cbtl.DisplayMember = "TenTL";
            cbtl.ValueMember = "MaTL";
            cbtl.DataSource = db.ReadData("SELECT * FROM TheLoai");

            // 2.3 DataGridView hiển thị danh sách sách
            LoadSach();
        }

        // 2.3 Nạp DataGridView, cột "Thể loại" hiển thị tên thể loại (JOIN trong ReadSach)
        // 3.2 Có thêm cột "Giá trị" (tính bằng TinhGiaTri), định dạng + căn phải trong DinhDangBang
        // >>> SỬA 6: đổi tên hàm ReadSach nếu bạn đã đổi ở DataProcessing (SỬA 3)
        void LoadSach()
        {
            dgv.DataSource = db.ReadSach();
            DataProcessing.DinhDangBang(dgv);
        }

        // 2.3 Chọn một dòng trên DataGridView -> hiển thị lên các ô nhập
        // >>> SỬA 7: các dòng gán dữ liệu của dòng đang chọn lên ô nhập (tên cột trong r["..."], tên ô nhập)
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var r = dgv.CurrentRow?.DataBoundItem as DataRowView;
            if (r == null) return;

            tmasach.Text = r["MaSach"].ToString();
            ttensach.Text = r["TenSach"].ToString();
            ttacgia.Text = r["TacGia"].ToString();
            tnamxb.Text = r["NamXB"].ToString();
            cbtl.Text = r["TenTL"].ToString();
            tsl.Text = r["SoLuong"].ToString();
            tdg.Text = r["DonGia"].ToString();
        }

        // ---------- 2.4 Nút Thêm (Alt+T) ----------
        private void bthem_Click(object sender, EventArgs e)
        {
            // >>> SỬA 8: các bước kiểm tra 2.4.1 -> 2.4.6 theo yêu cầu của đề (tên ô nhập, điều kiện, câu thông báo)
            // 2.4.1 Kiểm tra không để trống các ô
            if (tmasach.Text.Trim() == "" || ttensach.Text.Trim() == "" || ttacgia.Text.Trim() == "" ||
                tnamxb.Text.Trim() == "" || tsl.Text.Trim() == "" || tdg.Text.Trim() == "" ||
                cbtl.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin, không để trống ô nào!");
                return;
            }

            // 2.4.2 Mã sách có dạng "S" + 4 chữ số
            string ma = tmasach.Text.Trim();
            if (ma.Length != 5 || ma[0] != 'S' || !ma.Substring(1).All(char.IsDigit))
            {
                MessageBox.Show("Mã sách phải có dạng S + 4 chữ số (ví dụ S0001)!");
                return;
            }

            // 2.4.3 Mã sách không trùng (ma đã đúng dạng S + 4 chữ số nên ghép chuỗi an toàn)
            if (db.ReadData($"SELECT MaSach FROM Sach WHERE MaSach = '{ma}'").Rows.Count > 0)
            {
                MessageBox.Show("Mã sách đã tồn tại!");
                return;
            }

            // 2.4.4 Năm xuất bản từ 1900 đến năm hiện tại
            int nam;
            if (!int.TryParse(tnamxb.Text, out nam) || nam < 1900 || nam > DateTime.Now.Year)
            {
                MessageBox.Show("Năm xuất bản phải là số từ 1900 đến " + DateTime.Now.Year + "!");
                return;
            }

            // 2.4.5 Số lượng >= 0
            int sl;
            if (!int.TryParse(tsl.Text, out sl) || sl < 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên >= 0!");
                return;
            }

            // 2.4.6 Đơn giá > 0
            decimal dg;
            if (!decimal.TryParse(tdg.Text, out dg) || dg <= 0)
            {
                MessageBox.Show("Đơn giá phải là số nguyên > 0!");
                return;
            }

            // >>> SỬA 9: tên bảng và các SqlParameter của câu INSERT (đúng thứ tự cột trong bảng)
            // 2.4.7 Hợp lệ -> thêm vào CSDL (dùng SqlParameter) và nạp lại DataGridView
            db.ChangeData(
                "INSERT INTO Sach VALUES(@ma, @ten, @tg, @nam, @tl, @sl, @dg)",
                new SqlParameter("@ma", ma),
                new SqlParameter("@ten", ttensach.Text.Trim()),
                new SqlParameter("@tg", ttacgia.Text.Trim()),
                new SqlParameter("@nam", nam),
                new SqlParameter("@tl", cbtl.SelectedValue),
                new SqlParameter("@sl", sl),
                new SqlParameter("@dg", dg));

            LoadSach();
            MessageBox.Show("Thêm sách thành công!");
        }

        // ---------- 2.5 Nút Xóa (Alt+X) ----------
        private void bxoa_Click(object sender, EventArgs e)
        {
            // 2.5.1 Yêu cầu chọn một dòng
            if (dgv.CurrentRow == null || dgv.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn một dòng cần xóa!");
                return;
            }

            // 2.5.2 Hỏi xác nhận Yes/No trước khi xóa
            if (MessageBox.Show("Bạn có chắc muốn xóa sách này không?", "Xác nhận",
                                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            // >>> SỬA 10: tên bảng, cột khóa chính (MaSach) trong câu DELETE
            db.ChangeData("DELETE FROM Sach WHERE MaSach = @ma",
                new SqlParameter("@ma", dgv.CurrentRow.Cells["MaSach"].Value));
            LoadSach();
        }

        // ---------- 2.5 Nút Thống kê (Alt+K) ----------
        private void bthongke_Click(object sender, EventArgs e)
        {
            // 2.5.3 Mở Form 2 bằng ShowDialog
            new frmThongKe().ShowDialog();
        }

        // ---------- 2.5 Nút Thoát (Alt+H) ----------
        private void bthoat_Click(object sender, EventArgs e)
        {
            // 2.5.4 Hỏi "Bạn có muốn thoát không?" (Yes/No)
            if (MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận",
                                MessageBoxButtons.YesNo) == DialogResult.Yes) Close();
        }
    }
}