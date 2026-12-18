using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;

namespace KTHP_LTTQ.Classes
{
    // ===== BÁO CÁO DÙNG CHUNG (Câu 5) - KHÔNG CẦN SỬA khi đổi đề =====
    // Chỉ cần gán các thuộc tính ở dưới rồi gọi XemVaXuatPdf() (xem ví dụ trong frmThongKe.bxuat_Click)
    internal class BaoCao
    {
        // ----- Thông tin cần gán -----
        public string TieuDeTrai;                  // dòng đầu bên trái, vd "THƯ VIỆN TRUNG TÂM"
        public string TieuDe;                      // tiêu đề báo cáo
        public string DongLoc;                     // dòng "Thể loại: ..." / "Lớp: ..."
        public DataTable Dt;                       // dữ liệu đang hiển thị
        public string[] Cot;                       // tên các cột trong DataTable (không tính STT)
        public string[] TieuDeCot;                 // tiêu đề tương ứng
        public float[] RongCot;                    // độ rộng tương ứng (tổng nên <= 590)
        public string[] CotSo = new string[0];     // cột hiển thị dạng 1.234.567, căn phải
        public string CotTong;                     // cột tính TỔNG CỘNG (phải là cột CUỐI)

        // ----- Nội bộ -----
        const int DONG_MOI_TRANG = 25;
        const float RONG_STT = 35;
        CultureInfo vn = new CultureInfo("vi-VN");
        Font fTD = new Font("Arial", 16, FontStyle.Bold);
        Font fB = new Font("Arial", 10);
        Font fBB = new Font("Arial", 10, FontStyle.Bold);
        Font fI = new Font("Arial", 10, FontStyle.Italic);
        int trang;

        // 5.1 + 5.3: xem báo cáo, rồi xuất ra file PDF
        public void XemVaXuatPdf()
        {
            PrintDocument pd = new PrintDocument();
            pd.BeginPrint += (s, ev) => trang = 0;
            pd.PrintPage += InTrang;

            using (PrintPreviewDialog xem = new PrintPreviewDialog())
            {
                xem.Document = pd;
                xem.WindowState = FormWindowState.Maximized;
                xem.ShowDialog();
            }

            if (MessageBox.Show("Bạn có muốn lưu báo cáo ra file PDF không?", "Xuất báo cáo",
                                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF (*.pdf)|*.pdf";
                sfd.FileName = "BaoCao.pdf";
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

        bool LaCotSo(string cot)
        {
            return Array.IndexOf(CotSo, cot) >= 0;
        }

        // Chữ hiển thị trong ô
        string DinhDang(DataRow r, string cot)
        {
            object v = r[cot];
            if (LaCotSo(cot)) return Convert.ToDecimal(v).ToString("N0", vn);
            if (v is DateTime) return ((DateTime)v).ToString("dd/MM/yyyy");
            return v.ToString();
        }

        // Căn lề: cột số tiền -> phải; chữ -> trái; còn lại (năm, số lượng, ngày...) -> giữa
        StringAlignment Can(string cot)
        {
            if (LaCotSo(cot)) return StringAlignment.Far;
            return Dt.Columns[cot].DataType == typeof(string) ? StringAlignment.Near : StringAlignment.Center;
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

        // Vẽ từng trang
        void InTrang(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float L = e.MarginBounds.Left, R = e.MarginBounds.Right, y = e.MarginBounds.Top;

            int soCot = Cot.Length + 1;                 // +1 cho cột STT
            float[] w = new float[soCot];
            string[] tieuDe = new string[soCot];
            w[0] = RONG_STT; tieuDe[0] = "STT";
            for (int c = 1; c < soCot; c++) { w[c] = RongCot[c - 1]; tieuDe[c] = TieuDeCot[c - 1]; }

            int n = Dt.Rows.Count;
            int tongTrang = (n + DONG_MOI_TRANG - 1) / DONG_MOI_TRANG;

            // 5.1 Tiêu đề, ngày lập, thể loại/lớp đang lọc (chỉ ở trang đầu)
            if (trang == 0)
            {
                VeO(g, TieuDeTrai, fB, L, y, 350, 24, StringAlignment.Near, false);
                VeO(g, "Ngày lập: " + DateTime.Now.ToString("dd/MM/yyyy"), fB, R - 200, y, 200, 24, StringAlignment.Far, false);
                y += 40;
                VeO(g, TieuDe, fTD, L, y, R - L, 30, StringAlignment.Center, false);
                y += 35;
                VeO(g, DongLoc, fBB, L, y, R - L, 24, StringAlignment.Center, false);
                y += 40;
            }

            // 5.2 Dòng tiêu đề cột
            float x = L;
            for (int c = 0; c < soCot; c++)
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
                DataRow r = Dt.Rows[i];
                x = L;
                VeO(g, (i + 1).ToString(), fB, x, y, w[0], 24, StringAlignment.Center, true);   // STT
                x += w[0];
                for (int c = 1; c < soCot; c++)
                {
                    string ten = Cot[c - 1];
                    VeO(g, DinhDang(r, ten), fB, x, y, w[c], 24, Can(ten), true);
                    x += w[c];
                }
                y += 24;
            }

            // 5.2 Dòng TỔNG CỘNG + người lập biểu (chỉ ở trang cuối)
            if (trang == tongTrang - 1)
            {
                decimal tong = 0;
                foreach (DataRow r in Dt.Rows) tong += Convert.ToDecimal(r[CotTong]);

                float wTruoc = 0;
                for (int c = 0; c < soCot - 1; c++) wTruoc += w[c];
                VeO(g, "TỔNG CỘNG", fBB, L, y, wTruoc, 24, StringAlignment.Center, true);
                VeO(g, tong.ToString("N0", vn), fBB, L + wTruoc, y, w[soCot - 1], 24, StringAlignment.Far, true);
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