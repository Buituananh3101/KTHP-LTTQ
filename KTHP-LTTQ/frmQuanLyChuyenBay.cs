using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using KTHP_LTTQ.Classes;

namespace KTHP_LTTQ
{
    public partial class frmQuanLyChuyenBay : Form
    {
        DataProcessing db = new DataProcessing();

        public frmQuanLyChuyenBay()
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
            cMaHang.ValueMember = "MaHang";
            cMaHang.DisplayMember = "TenHang";
            cMaHang.DataSource = db.ReadData("SELECT * FROM HangHangKhong");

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

            tMaCB.Text = r["MaCB"].ToString();
            cMaHang.Text = r["TenHang"].ToString();
            tNoiDi.Text = r["NoiDi"].ToString();
            tNoiDen.Text = r["NoiDen"].ToString();
            dNgayBay.Value = (DateTime)r["NgayBay"];
            tSoGhe.Text = r["SoGhe"].ToString();
            tSoVeDaBan.Text = r["SoVeDaBan"].ToString();
            tGiaVe.Text = r["GiaVe"].ToString();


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
            if (tMaCB.Text.Trim() == "" 
                || cMaHang.SelectedValue == null 
                || tNoiDi.Text.Trim() == ""
                || tNoiDen.Text.Trim() == ""
                || tSoGhe.Text.Trim() == ""
                || tSoVeDaBan.Text.Trim() == ""
                || tGiaVe.Text.Trim() == ""
            )
            {MessageBox.Show("Vui lòng nhập đầy đủ thông tin, không để trống ô nào!");return;}

            //cMaKH.SelectedValue == null
            //tSoLuong.Text.Trim() == ""

            // 2.4.2 dạng "XX" + n chữ số
            string ma = tMaCB.Text.Trim();
            if (ma.Length != 5
                || ma[0]< 'A' || ma[0] > 'Z'
                || ma[1] < 'A' || ma[1] > 'Z'
                || !ma.Substring(2).All(char.IsDigit))
            { MessageBox.Show("ma 2 chu hoa va 3 so"); return; }

            // 2.4.3 Mã không trùng
            if (db.ReadData($"SELECT MaCB FROM ChuyenBay WHERE MaCB = '{ma}'").Rows.Count > 0)
            { MessageBox.Show("Mã đã tồn tại!"); return; }

            //// 2.4.4 Năm xuất bản từ 1900 đến năm hiện tại
            //int nam;
            //if (!int.TryParse(tTenHang.Text, out nam) 
            //    || nam < 1900 
            //    || nam > DateTime.Now.Year)
            //{ MessageBox.Show("Năm xuất bản phải là số từ 1900 đến " + DateTime.Now.Year + "!"); return; }

            if (tNoiDi.Text==tNoiDen.Text)
            { MessageBox.Show("di den giong nhau!"); return; }

            //// 2.4.5 Số lượng >= 0
            int ve,ghe;
            if (
                !int.TryParse(tSoGhe.Text, out ghe)
               || ghe <= 0
             )
            { MessageBox.Show("Ghe duong"); return; }
            if (!int.TryParse(tSoVeDaBan.Text, out ve)
                || !int.TryParse(tSoGhe.Text, out ghe)
                || ve<0
                || ve>ghe
              )
            { MessageBox.Show("ve phai tu 0 den so ghe"); return; }

            //// 2.4.6 Đơn giá > 0
            //decimal dg;
            //if (!decimal.TryParse(tDonGia.Text, out dg) 
            //    || dg <= 0)
            //{ MessageBox.Show("Đơn giá phải là số nguyên > 0!"); return; }

            // >>> SỬA 9: 
            // 2.4.7 Hợp lệ -> thêm 
            db.ChangeData(
                "INSERT INTO ChuyenBay VALUES(@ma, @te, @tg, @na, @tl, @sl, @dg,@gv)",
                new SqlParameter("@ma", tMaCB.Text.Trim()),
                new SqlParameter("@te", cMaHang.SelectedValue),
                new SqlParameter("@tg", tNoiDi.Text.Trim()),
                new SqlParameter("@na", tNoiDen.Text.Trim()),
                new SqlParameter("@tl", dNgayBay.Value.Date),
                new SqlParameter("@sl", tSoGhe.Text.Trim()),
                new SqlParameter("@dg", tSoVeDaBan.Text.Trim()),
                new SqlParameter("@gv", tGiaVe.Text.Trim())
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
                "DELETE FROM ChuyenBay WHERE MaCB = @ma",
                new SqlParameter("@ma", dgv.CurrentRow.Cells["MaCB"].Value));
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