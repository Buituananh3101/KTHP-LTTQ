namespace KTHP_LTTQ
{
    partial class frmQuanLyChuyenBay
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tMaCB = new System.Windows.Forms.TextBox();
            this.bthem = new System.Windows.Forms.Button();
            this.bxoa = new System.Windows.Forms.Button();
            this.bthongke = new System.Windows.Forms.Button();
            this.bthoat = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.cMaHang = new System.Windows.Forms.ComboBox();
            this.dNgayBay = new System.Windows.Forms.DateTimePicker();
            this.tNoiDi = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tSoGhe = new System.Windows.Forms.TextBox();
            this.tGiaVe = new System.Windows.Forms.TextBox();
            this.tSoVeDaBan = new System.Windows.Forms.TextBox();
            this.tNoiDen = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thông tin chuyến bay";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Mã CB";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(42, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Hãng";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(42, 148);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Nơi đi";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(42, 188);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Nơi đến";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(515, 68);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Ngày bay";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(515, 108);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Số ghế";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(29, 269);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(170, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "Danh sách chuyến bay";
            // 
            // tMaCB
            // 
            this.tMaCB.Location = new System.Drawing.Point(161, 64);
            this.tMaCB.Name = "tMaCB";
            this.tMaCB.Size = new System.Drawing.Size(300, 26);
            this.tMaCB.TabIndex = 1;
            // 
            // bthem
            // 
            this.bthem.Location = new System.Drawing.Point(228, 231);
            this.bthem.Name = "bthem";
            this.bthem.Size = new System.Drawing.Size(75, 30);
            this.bthem.TabIndex = 8;
            this.bthem.Text = "Thêm";
            this.bthem.UseVisualStyleBackColor = true;
            this.bthem.Click += new System.EventHandler(this.bthem_Click);
            // 
            // bxoa
            // 
            this.bxoa.Location = new System.Drawing.Point(381, 231);
            this.bxoa.Name = "bxoa";
            this.bxoa.Size = new System.Drawing.Size(75, 30);
            this.bxoa.TabIndex = 9;
            this.bxoa.Text = "Xóa";
            this.bxoa.UseVisualStyleBackColor = true;
            this.bxoa.Click += new System.EventHandler(this.bxoa_Click);
            // 
            // bthongke
            // 
            this.bthongke.Location = new System.Drawing.Point(534, 231);
            this.bthongke.Name = "bthongke";
            this.bthongke.Size = new System.Drawing.Size(101, 30);
            this.bthongke.TabIndex = 10;
            this.bthongke.Text = "Thống kê";
            this.bthongke.UseVisualStyleBackColor = true;
            this.bthongke.Click += new System.EventHandler(this.bthongke_Click);
            // 
            // bthoat
            // 
            this.bthoat.Location = new System.Drawing.Point(687, 231);
            this.bthoat.Name = "bthoat";
            this.bthoat.Size = new System.Drawing.Size(75, 30);
            this.bthoat.TabIndex = 11;
            this.bthoat.Text = "Thoát";
            this.bthoat.UseVisualStyleBackColor = true;
            this.bthoat.Click += new System.EventHandler(this.bthoat_Click);
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(46, 301);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersWidth = 62;
            this.dgv.RowTemplate.Height = 28;
            this.dgv.Size = new System.Drawing.Size(879, 301);
            this.dgv.TabIndex = 12;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // 
            // cMaHang
            // 
            this.cMaHang.FormattingEnabled = true;
            this.cMaHang.Location = new System.Drawing.Point(161, 105);
            this.cMaHang.Name = "cMaHang";
            this.cMaHang.Size = new System.Drawing.Size(300, 28);
            this.cMaHang.TabIndex = 14;
            // 
            // dNgayBay
            // 
            this.dNgayBay.Location = new System.Drawing.Point(625, 68);
            this.dNgayBay.Name = "dNgayBay";
            this.dNgayBay.Size = new System.Drawing.Size(295, 26);
            this.dNgayBay.TabIndex = 16;
            // 
            // tNoiDi
            // 
            this.tNoiDi.Location = new System.Drawing.Point(161, 145);
            this.tNoiDi.Name = "tNoiDi";
            this.tNoiDi.Size = new System.Drawing.Size(300, 26);
            this.tNoiDi.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(515, 151);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(82, 20);
            this.label8.TabIndex = 0;
            this.label8.Text = "Vé đã bán";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(515, 191);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(54, 20);
            this.label10.TabIndex = 0;
            this.label10.Text = "Giá vé";
            // 
            // tSoGhe
            // 
            this.tSoGhe.Location = new System.Drawing.Point(625, 108);
            this.tSoGhe.Name = "tSoGhe";
            this.tSoGhe.Size = new System.Drawing.Size(300, 26);
            this.tSoGhe.TabIndex = 1;
            // 
            // tGiaVe
            // 
            this.tGiaVe.Location = new System.Drawing.Point(625, 188);
            this.tGiaVe.Name = "tGiaVe";
            this.tGiaVe.Size = new System.Drawing.Size(300, 26);
            this.tGiaVe.TabIndex = 1;
            // 
            // tSoVeDaBan
            // 
            this.tSoVeDaBan.Location = new System.Drawing.Point(625, 148);
            this.tSoVeDaBan.Name = "tSoVeDaBan";
            this.tSoVeDaBan.Size = new System.Drawing.Size(300, 26);
            this.tSoVeDaBan.TabIndex = 1;
            // 
            // tNoiDen
            // 
            this.tNoiDen.Location = new System.Drawing.Point(161, 191);
            this.tNoiDen.Name = "tNoiDen";
            this.tNoiDen.Size = new System.Drawing.Size(300, 26);
            this.tNoiDen.TabIndex = 1;
            // 
            // frmQuanLyChuyenBay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 614);
            this.Controls.Add(this.dNgayBay);
            this.Controls.Add(this.cMaHang);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.bthoat);
            this.Controls.Add(this.bthongke);
            this.Controls.Add(this.bxoa);
            this.Controls.Add(this.bthem);
            this.Controls.Add(this.tGiaVe);
            this.Controls.Add(this.tSoGhe);
            this.Controls.Add(this.tNoiDen);
            this.Controls.Add(this.tSoVeDaBan);
            this.Controls.Add(this.tNoiDi);
            this.Controls.Add(this.tMaCB);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmQuanLyChuyenBay";
            this.Text = "Quản lý Chuyến Bay- frmQuanLyChuyenBay";
            this.Load += new System.EventHandler(this.frmQuanLySach_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tMaCB;
        private System.Windows.Forms.Button bthem;
        private System.Windows.Forms.Button bxoa;
        private System.Windows.Forms.Button bthongke;
        private System.Windows.Forms.Button bthoat;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.ComboBox cMaHang;
        private System.Windows.Forms.DateTimePicker dNgayBay;
        private System.Windows.Forms.TextBox tNoiDi;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tSoGhe;
        private System.Windows.Forms.TextBox tGiaVe;
        private System.Windows.Forms.TextBox tSoVeDaBan;
        private System.Windows.Forms.TextBox tNoiDen;
    }
}
