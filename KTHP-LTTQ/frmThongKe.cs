using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using KTHP_LTTQ.Classes;

namespace KTHP_LTTQ
{
    // ===== CÂU 4: Form 2 - frmThongKe =====
    // 4.1 ComboBox "Lớp" có mục "Tất cả" ở đầu, chọn sẵn; DataGridView hiển thị toàn bộ -> frmThongKe_Load
    // 4.2 Nút Tìm kiếm (Alt+T) -> btimkiem_Click
    // 4.3 Thống kê số sinh viên + tổng học bổng; nút Đóng (Alt+N) -> HienThi, bdong_Click
    // ===== CÂU 5: Báo cáo (xuất PDF) =====
    // 5.1 Nút Xuất báo cáo (Alt+X): kiểm tra dữ liệu, tiêu đề, ngày lập, tên lớp -> bxuat_Click, InTrang
    // 5.2 Bảng dữ liệu: STT, Mã SV, Họ tên, ..., dòng TỔNG CỘNG -> InTrang
    // 5.3 Xuất ra file PDF -> bxuat_Click (SaveFileDialog + Microsoft Print to PDF)
    public partial class frmThongKe : Form
    {
        DataProcessing db = new DataProcessing();
        CultureInfo vn = new CultureInfo("vi-VN");

        string lopDangLoc = "Tất cả";   // tên lớp đang lọc (dùng cho báo cáo)

        // dữ liệu và trạng thái khi in báo cáo
        DataTable dtBC;
        int trang;
        const int DONG_MOI_TRANG = 25;
        Font fTD = new Font("Arial", 16, FontStyle.Bold);
        Font fB = new Font("Arial", 10);
        Font fBB = new Font("Arial", 10, FontStyle.Bold);
        Font fI = new Font("Arial", 10, FontStyle.Italic);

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

            // 4.1 ComboBox "Lớp": thêm mục "Tất cả" ở đầu danh sách và chọn sẵn
            DataTable dtLop = db.ReadData("SELECT * FROM Lop");
            DataRow tatCa = dtLop.NewRow();
            tatCa["MaLop"] = "";
            tatCa["TenLop"] = "Tất cả";
            dtLop.Rows.InsertAt(tatCa, 0);

            cblop.DisplayMember = "TenLop";
            cblop.ValueMember = "MaLop";
            cblop.DataSource = dtLop;
            cblop.SelectedIndex = 0;

            // 4.1 DataGridView hiển thị toàn bộ sinh viên
            HienThi("");
        }

        // Nạp DataGridView theo mã lớp ("" = tất cả), đồng thời cập nhật thống kê
        // Trả về số dòng tìm được
        int HienThi(string maLop)
        {
            DataTable dt = db.ReadSinhVien(maLop);
            dgv.DataSource = dt;
            DataProcessing.DinhDangBang(dgv);   // 3.2 cột Học bổng cũng có ở Form 2

            // 4.3 Thống kê theo kết quả đang hiển thị: số sinh viên + tổng học bổng
            int tong = 0;
            foreach (DataRow r in dt.Rows) tong += (int)r["HocBong"];
            lsosv.Text = "Số sinh viên: " + dt.Rows.Count;
            ltonghb.Text = "Tổng học bổng: " + tong.ToString("N0", vn);

            return dt.Rows.Count;
        }

        // ---------- 4.2 Nút Tìm kiếm (Alt+T) ----------
        private void btimkiem_Click(object sender, EventArgs e)
        {
            string maLop = cblop.SelectedValue == null ? "" : cblop.SelectedValue.ToString();
            lopDangLoc = cblop.Text;

            // hiển thị các sinh viên thuộc lớp đã chọn
            if (HienThi(maLop) == 0)
                MessageBox.Show("Không tìm thấy dữ liệu");
        }

        // ---------- 4.3 Nút Đóng (Alt+N) ----------
        private void bdong_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ---------- 5.1 / 5.3 Nút Xuất báo cáo (Alt+X) ----------
        private void bxuat_Click(object sender, EventArgs e)
        {
            // 5.1 Không có dữ liệu thì thông báo
            dtBC = dgv.DataSource as DataTable;
            if (dtBC == null || dtBC.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất báo cáo!");
                return;
            }

            PrintDocument pd = new PrintDocument();
            pd.BeginPrint += (s, ev) => trang = 0;
            pd.PrintPage += InTrang;

            // Xem báo cáo trước
            using (PrintPreviewDialog xem = new PrintPreviewDialog())
            {
                xem.Document = pd;
                xem.WindowState = FormWindowState.Maximized;
                xem.ShowDialog();
            }

            // 5.3 Xuất ra file PDF
            if (MessageBox.Show("Bạn có muốn lưu báo cáo ra file PDF không?", "Xuất báo cáo",
                                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF (*.pdf)|*.pdf";
                sfd.FileName = "DanhSachXetHocBong.pdf";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                pd.PrinterSettings.PrintToFile = true;
                pd.PrinterSettings.PrintFileName = sfd.FileName;
                if (!pd.PrinterSettings.IsValid)
                {
                    MessageBox.Show("Máy chưa có máy in \"Microsoft Print to PDF\"!");
                    return;
                }
                pd.Print();
                MessageBox.Show("Đã xuất báo cáo: " + sfd.FileName);
            }
        }

        // Vẽ một ô chữ (ke = true thì vẽ khung)
        void VeO(Graphics g, string s, Font f, float x, float y, float w, float h, StringAlignment can, bool ke)
        {
            if (ke) g.DrawRectangle(Pens.Black, x, y, w, h);
            StringFormat sf = new StringFormat();
            sf.Alignment = can;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(s, f, Brushes.Black, new RectangleF(x + 2, y, w - 4, h), sf);
        }

        // Vẽ từng trang báo cáo
        void InTrang(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float L = e.MarginBounds.Left, R = e.MarginBounds.Right, y = e.MarginBounds.Top;
            float[] w = { 35, 75, 125, 55, 80, 55, 70, 90 };
            string[] tieuDe = { "STT", "Mã SV", "Họ tên", "Giới tính", "Ngày sinh", "Điểm TB", "Số tín chỉ", "Học bổng" };
            StringAlignment[] can = { StringAlignment.Center, StringAlignment.Near, StringAlignment.Near,
                                      StringAlignment.Center, StringAlignment.Center, StringAlignment.Center,
                                      StringAlignment.Center, StringAlignment.Far };
            int n = dtBC.Rows.Count;
            int tongTrang = (n + DONG_MOI_TRANG - 1) / DONG_MOI_TRANG;

            // 5.1 Tiêu đề, ngày lập, tên lớp đang lọc (chỉ ở trang đầu)
            if (trang == 0)
            {
                VeO(g, "TRƯỜNG ĐẠI HỌC ............ - KHOA CNTT", fB, L, y, 350, 24, StringAlignment.Near, false);
                VeO(g, "Ngày lập: " + DateTime.Now.ToString("dd/MM/yyyy"), fB, R - 200, y, 200, 24, StringAlignment.Far, false);
                y += 40;
                VeO(g, "DANH SÁCH XÉT HỌC BỔNG", fTD, L, y, R - L, 30, StringAlignment.Center, false);
                y += 35;
                VeO(g, "Lớp: " + lopDangLoc, fBB, L, y, R - L, 24, StringAlignment.Center, false);
                y += 40;
            }

            // 5.2 Dòng tiêu đề cột
            float x = L;
            for (int c = 0; c < 8; c++)
            {
                VeO(g, tieuDe[c], fBB, x, y, w[c], 26, StringAlignment.Center, true);
                x += w[c];
            }
            y += 26;

            // 5.2 Các dòng dữ liệu
            int dau = trang * DONG_MOI_TRANG;
            int cuoi = Math.Min(n, dau + DONG_MOI_TRANG);
            for (int i = dau; i < cuoi; i++)
            {
                DataRow r = dtBC.Rows[i];
                string[] o = {
                    (i + 1).ToString(),
                    r["MaSV"].ToString(),
                    r["HoTen"].ToString(),
                    r["GioiTinh"].ToString(),
                    ((DateTime)r["NgaySinh"]).ToString("dd/MM/yyyy"),
                    r["DiemTB"].ToString(),
                    r["SoTinChi"].ToString(),
                    ((int)r["HocBong"]).ToString("N0", vn)
                };
                x = L;
                for (int c = 0; c < 8; c++)
                {
                    VeO(g, o[c], fB, x, y, w[c], 24, can[c], true);
                    x += w[c];
                }
                y += 24;
            }

            // 5.2 Dòng TỔNG CỘNG + người lập biểu (chỉ ở trang cuối)
            if (trang == tongTrang - 1)
            {
                int tong = 0;
                foreach (DataRow r in dtBC.Rows) tong += (int)r["HocBong"];

                float wTruoc = 0;
                for (int c = 0; c < 7; c++) wTruoc += w[c];
                VeO(g, "TỔNG CỘNG", fBB, L, y, wTruoc, 24, StringAlignment.Center, true);
                VeO(g, tong.ToString("N0", vn), fBB, L + wTruoc, y, w[7], 24, StringAlignment.Far, true);
                y += 45;

                VeO(g, "Người lập biểu", fBB, R - 200, y, 200, 22, StringAlignment.Center, false);
                VeO(g, "(Ký, ghi rõ họ tên)", fI, R - 200, y + 22, 200, 22, StringAlignment.Center, false);
            }

            // Số trang
            VeO(g, "Trang " + (trang + 1) + "/" + tongTrang, fB, L, e.MarginBounds.Bottom - 24, R - L, 24, StringAlignment.Center, false);

            trang++;
            e.HasMorePages = trang < tongTrang;
        }
    }
}
