using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using KTHP_LTTQ.Classes;

namespace KTHP_LTTQ
{
    // ===== CÂU 2: Form 1 - frmQuanLySinhVien =====
    // 1.1 Tạo CSDL            -> file QLSinhVien.sql
    // 1.2 Nhập dữ liệu mẫu    -> file QLSinhVien.sql
    // 2.3 Khi Form hiển thị   -> frmQuanLySinhVien_Load, LoadSV, dgv_CellClick
    // 2.4 Nút Thêm            -> bthem_Click
    // 2.5 Nút Xóa, Thống kê, Thoát -> bxoa_Click, bthongke_Click, bthoat_Click
    // ===== CÂU 3: Học bổng (file DataProcessing.cs) =====
    // 3.1 Phương thức TinhHocBong
    // 3.2 Cột "Học bổng" trong DataGridView -> ReadSinhVien + DinhDangBang (gọi trong LoadSV)
    public partial class frmQuanLySinhVien : Form
    {
        DataProcessing db = new DataProcessing();

        public frmQuanLySinhVien()
        {
            InitializeComponent();
        }

        // ---------- 2.3 Khi Form hiển thị ----------
        private void frmQuanLySinhVien_Load(object sender, EventArgs e)
        {
            // Yêu cầu chung: gán phím tắt bằng ký tự & trong Text
            bthem.Text = "&Thêm";            // Alt+T
            bxoa.Text = "&Xóa";              // Alt+X
            bthongke.Text = "Thống &kê";     // Alt+K
            bthoat.Text = "T&hoát";          // Alt+H

            // 2.3 ComboBox "Lớp" lấy dữ liệu từ bảng Lop
            cblop.DataSource = db.ReadData("SELECT * FROM Lop");
            cblop.DisplayMember = "TenLop";
            cblop.ValueMember = "MaLop";

            // 2.3 DataGridView hiển thị danh sách sinh viên
            LoadSV();
        }

        // 2.3 Nạp DataGridView, cột "Lớp" hiển thị tên lớp (JOIN trong ReadSinhVien)
        // 3.2 Có thêm cột "Học bổng" (tính bằng TinhHocBong), định dạng + căn phải trong DinhDangBang
        void LoadSV()
        {
            dgv.DataSource = db.ReadSinhVien();
            DataProcessing.DinhDangBang(dgv);
        }

        // 2.3 Chọn một dòng trên DataGridView -> hiển thị lên các ô nhập
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var r = dgv.CurrentRow?.DataBoundItem as DataRowView;
            if (r == null) return;

            tmsv.Text = r["MaSV"].ToString();
            tten.Text = r["HoTen"].ToString();
            rbnam.Checked = r["GioiTinh"].ToString() == "Nam";
            rbnu.Checked = !rbnam.Checked;
            dtyns.Value = (DateTime)r["NgaySinh"];
            cblop.Text = r["TenLop"].ToString();
            tdtb.Text = r["DiemTB"].ToString();
            tstc.Text = r["SoTinChi"].ToString();
        }

        // ---------- 2.4 Nút Thêm (Alt+T) ----------
        private void bthem_Click(object sender, EventArgs e)
        {
            // 2.4.1 Kiểm tra không để trống các ô
            if (tmsv.Text.Trim() == "" 
                || tten.Text.Trim() == "" 
                || tdtb.Text.Trim() == "" 
                || tstc.Text.Trim() == "" 
                || cblop.SelectedValue == null 
                || (!rbnam.Checked && !rbnu.Checked))
            { MessageBox.Show("Vui lòng nhập đầy đủ thông tin, không để trống ô nào!"); return; }

            // 2.4.2 Mã SV gồm đúng 8 chữ số
            string ma = tmsv.Text.Trim();
            if (ma.Length != 8 || !ma.All(char.IsDigit))
            { MessageBox.Show("Mã SV phải gồm đúng 8 chữ số!"); return; }

            // 2.4.3 Mã SV không trùng
            if (db.ReadData($"SELECT MaSV FROM SinhVien WHERE MaSV = '{ma}'").Rows.Count > 0)
            { MessageBox.Show("Mã SV đã tồn tại!"); return; }

            // 2.4.4 Điểm TB từ 0 đến 10
            double diem;
            if (!double.TryParse(tdtb.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out diem) || diem < 0 || diem > 10)
            { MessageBox.Show("Điểm TB phải là số từ 0 đến 10!"); return; }

            // 2.4.5 Số tín chỉ từ 0 đến 160
            int tc;
            if (!int.TryParse(tstc.Text.Trim(), out tc) || tc < 0 || tc > 160)
            { MessageBox.Show("Số tín chỉ phải là số nguyên từ 0 đến 160!"); return; }

            // 2.4.6 Hợp lệ -> thêm vào CSDL (dùng SqlParameter) và nạp lại DataGridView
            db.ChangeData(
                "INSERT INTO SinhVien VALUES(@ma, @ten, @gt, @ns, @lop, @diem, @tc)",
                new SqlParameter("@ma", ma),
                new SqlParameter("@ten", tten.Text.Trim()),
                new SqlParameter("@gt", rbnam.Checked),
                new SqlParameter("@ns", dtyns.Value.Date),
                new SqlParameter("@lop", cblop.SelectedValue),
                new SqlParameter("@diem", diem),
                new SqlParameter("@tc", tc));

            LoadSV();
            MessageBox.Show("Thêm sinh viên thành công!");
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
            if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên này không?", "Xác nhận",
                                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            db.ChangeData("DELETE FROM SinhVien WHERE MaSV = @ma",
                new SqlParameter("@ma", dgv.CurrentRow.Cells["MaSV"].Value));
            LoadSV();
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