using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using KTHP_LTTQ.Classes;

namespace KTHP_LTTQ
{
    public partial class frmQuanLyBenhNhan : Form
    {
        DataProcessing db = new DataProcessing();

        public frmQuanLyBenhNhan()
        {
            InitializeComponent();
        }

        // ---------- 2.3 Khi Form hiển thị ----------
        private void frmQuanLySach_Load(object sender, EventArgs e)
        {
            // gán phím tắt 
            bthem.Text = "&Thêm";           
            bxoa.Text = "&Xóa";              
            bthongke.Text = "Thống &kê";     
            bthoat.Text = "T&hoát";

            // >>> SỬA 5: 
            // 2.3 ComboBox 
            cMaKhoa.ValueMember = "MaKhoa";
            cMaKhoa.DisplayMember = "TenKhoa";
            cMaKhoa.DataSource = db.ReadData("SELECT * FROM Khoa");

            // 2.3 dgv
            load();
        }

        // 2.3 Nạp dgv
        // 3.2 Thêm cột Giá trị
        // >>> SỬA 6: 
        void load()
        {
            dgv.DataSource = db.Read();
            DataProcessing.DinhDangBang(dgv);
        }

        // 2.3 Chọn một dòng trên DataGridView -> hiển thị lên các ô nhập
        // >>> SỬA 7: 
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var r = dgv.CurrentRow?.DataBoundItem as DataRowView;
            if (r == null) return;

            tMaBN.Text = r["MaBN"].ToString();
            tHoTen.Text = r["HoTen"].ToString();
            tNamSinh.Text = r["NamSinh"].ToString();
            cMaKhoa.Text = r["TenKhoa"].ToString();
            dNgayVao.Value = (DateTime)r["NgayVao"];
            dNgayRa.Value = (DateTime)r["NgayRa"];
            ckCoBHYT.Checked = Convert.ToBoolean(r["CoBHYT"]);

            //tTenSP.Text = r["TenSP"].ToString();
            //cMaLoai.Text = r["TenLoai"].ToString();
            //dtngay.Value = (DateTime)r["NgayNhap"];
            //ckDaThanhToan.Checked = Convert.ToBoolean(r["DaThanhToan"]);
        }

        // ---------- 2.4 Nút Thêm (Alt+T) ----------
        private void bthem_Click(object sender, EventArgs e)
        {
            // >>> SỬA 8:
            // 2.4.1 trống
            if (tMaBN.Text.Trim() == "" 
                || tHoTen.Text.Trim() == "" 
                || tNamSinh.Text.Trim() == "" 
                || cMaKhoa.SelectedValue == null
            )
            {MessageBox.Show("Vui lòng nhập đầy đủ thông tin, không để trống ô nào!");return;}

            //cMaKH.SelectedValue == null
            //tSoLuong.Text.Trim() == ""

            // 2.4.2 dạng "XX" + n chữ số
            string ma = tMaBN.Text.Trim();
            if (ma.Length != 6 
                || ma[0] != 'B' 
                || ma[1] != 'N' 
                || !ma.Substring(2).All(char.IsDigit)
            )
            { MessageBox.Show("Mã sai dạng"); return; }

            // 2.4.3 Mã không trùng
            if (db.ReadData($"SELECT MaBN FROM BenhNhan WHERE MaBN = '{ma}'").Rows.Count > 0)
            { MessageBox.Show("Mã đã tồn tại!"); return; }

            //// 2.4.4 Năm xuất bản từ 1900 đến năm hiện tại
            //int nam;
            //if (!int.TryParse(tTenHang.Text, out nam) 
            //    || nam < 1900 
            //    || nam > DateTime.Now.Year)
            //{ MessageBox.Show("Năm xuất bản phải là số từ 1900 đến " + DateTime.Now.Year + "!"); return; }

            if (dNgayRa.Value.Date < dNgayVao.Value.Date)
            { MessageBox.Show("Ngày ra viện không được nhỏ hơn ngày vào viện!"); return; }

            //// 2.4.5 Số lượng >= 0
            //int sl;
            //if (!int.TryParse(tSoLuong.Text, out sl) 
            //    || sl <= 0)
            //{ MessageBox.Show("Số lượng phải là số nguyên >= 0!"); return; }

            //// 2.4.6 Đơn giá > 0
            //decimal dg;
            //if (!decimal.TryParse(tDonGia.Text, out dg) 
            //    || dg <= 0)
            //{ MessageBox.Show("Đơn giá phải là số nguyên > 0!"); return; }

            // >>> SỬA 9: 
            // 2.4.7 Hợp lệ -> thêm 
            db.ChangeData(
                "INSERT INTO DonHang VALUES(@ma, @te, @tg, @na, @tl, @sl, @dg)",
                new SqlParameter("@ma", tMaBN.Text.Trim()),
                new SqlParameter("@te", tHoTen.Text.Trim()),
                new SqlParameter("@tg", tNamSinh.Text.Trim()),
                new SqlParameter("@na", cMaKhoa.SelectedValue),
                new SqlParameter("@tl", dNgayVao.Value.Date),
                new SqlParameter("@sl", dNgayRa.Value.Date),
                new SqlParameter("@dg", ckCoBHYT.Checked)
            );

                //tMaSP.Text.Trim()),
                //cMaLoai.SelectedValue),
                //dNgayNhap.Value.Date),
                //ckDaTT.Checked),

            load();
            MessageBox.Show("Thêm thành công!");
        }

        // ---------- 2.5 Nút Xóa (Alt+X) ----------
        private void bxoa_Click(object sender, EventArgs e)
        {
            // 2.5.1 chọn một dòng
            if (dgv.CurrentRow == null || dgv.CurrentRow.IsNewRow)
            {MessageBox.Show("Vui lòng chọn một dòng cần xóa!");return;}

            // 2.5.2 xác nhận trước khi xóa
            if (MessageBox.Show("Bạn có chắc muốn không?", "Xác nhận",MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            // >>> SỬA 10: 
            db.ChangeData(
                "DELETE FROM BenhNhan WHERE MaBN = @ma",
                new SqlParameter("@ma", dgv.CurrentRow.Cells["MaBN"].Value));
            load();
        }

        // 2.5
        private void bthongke_Click(object sender, EventArgs e)
        {
            // 2.5.3
            new frmThongKe().ShowDialog();
        }

        // 2.5
        private void bthoat_Click(object sender, EventArgs e)
        {
            // 2.5.4
            if (MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes) Close();
        }
    }
}