using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using KTHP_LTTQ.Classes;

namespace KTHP_LTTQ
{
    public partial class frmQuanDonHang : Form
    {
        DataProcessing db = new DataProcessing();

        public frmQuanDonHang()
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
            cMaKH.DisplayMember = "TenKH";
            cMaKH.ValueMember = "MaKH";
            cMaKH.DataSource = db.ReadData("SELECT * FROM KhachHang");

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

            tSoDH.Text = r["SoDH"].ToString();
            dNgayDat.Value = (DateTime)r["NgayDat"];
            cMaKH.Text = r["TenKH"].ToString();
            tTenHang.Text = r["TenHang"].ToString();
            tSoLuong.Text = r["SoLuong"].ToString();
            tDonGia.Text = r["DonGia"].ToString();
            ckDaThanhToan.Checked = Convert.ToBoolean(r["DaThanhToan"]);

            //tTenSP.Text = r["TenSP"].ToString();
            //cMaLoai.Text = r["TenLoai"].ToString();
            //dtngay.Value = (DateTime)r["NgayNhap"];     
        }

        // ---------- 2.4 Nút Thêm (Alt+T) ----------
        private void bthem_Click(object sender, EventArgs e)
        {
            // >>> SỬA 8:
            // 2.4.1 trống
            if (tSoDH.Text.Trim() == "" 
                || tTenHang.Text.Trim() == "" 
                || tSoLuong.Text.Trim() == "" 
                || tDonGia.Text.Trim() == "" 
                || cMaKH.SelectedValue == null
            )
            {MessageBox.Show("Vui lòng nhập đầy đủ thông tin, không để trống ô nào!");return;}

            //cMaKH.SelectedValue == null
            //tSoLuong.Text.Trim() == ""

            // 2.4.2 dạng "SP" + 4 chữ số
            string ma = tSoDH.Text.Trim();
            if (ma.Length != 6 
                || ma[0] != 'D' 
                || ma[1] != 'H' 
                || !ma.Substring(2).All(char.IsDigit)
            )
            { MessageBox.Show("Mã sai dạng"); return; }

            // 2.4.3 Mã không trùng
            if (db.ReadData($"SELECT SoDH FROM DonHang WHERE SoDH = '{ma}'").Rows.Count > 0)
            { MessageBox.Show("Mã đã tồn tại!"); return; }

            //// 2.4.4 Năm xuất bản từ 1900 đến năm hiện tại
            //int nam;
            //if (!int.TryParse(tTenHang.Text, out nam) || nam < 1900 || nam > DateTime.Now.Year)
            //{ MessageBox.Show("Năm xuất bản phải là số từ 1900 đến " + DateTime.Now.Year + "!"); return; }

            // 2.4.5 Số lượng >= 0
            int sl;
            if (!int.TryParse(tSoLuong.Text, out sl) || sl <= 0)
            { MessageBox.Show("Số lượng phải là số nguyên >= 0!"); return; }

            // 2.4.6 Đơn giá > 0
            decimal dg;
            if (!decimal.TryParse(tDonGia.Text, out dg) || dg <= 0)
            { MessageBox.Show("Đơn giá phải là số nguyên > 0!"); return; }

            // >>> SỬA 9: 
            // 2.4.7 Hợp lệ -> thêm 
            db.ChangeData(
                "INSERT INTO DonHang VALUES(@ma, @te, @tg, @na, @tl, @sl, @dg)",
                new SqlParameter("@ma", tSoDH.Text.Trim()),
                new SqlParameter("@te", dNgayDat.Value.Date),
                new SqlParameter("@tg", cMaKH.SelectedValue),
                new SqlParameter("@na", tTenHang.Text.Trim()),
                new SqlParameter("@tl", tSoLuong.Text.Trim()),
                new SqlParameter("@sl", tDonGia.Text.Trim()),
                new SqlParameter("@dg", ckDaThanhToan.Checked)
            );

                //tMaSP.Text.Trim()),
                //cMaLoai.SelectedValue),
                //dNgayNhap.Value.Date),
                //chkDaTT.Checked),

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
                "DELETE FROM DonHang WHERE SoDH = @ma",
                new SqlParameter("@ma", dgv.CurrentRow.Cells["SoDH"].Value));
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