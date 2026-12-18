namespace KTHP_LTTQ
{
    partial class frmQuanDonHang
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
            this.tSoDH = new System.Windows.Forms.TextBox();
            this.tTenHang = new System.Windows.Forms.TextBox();
            this.tDonGia = new System.Windows.Forms.TextBox();
            this.tSoLuong = new System.Windows.Forms.TextBox();
            this.bthem = new System.Windows.Forms.Button();
            this.bxoa = new System.Windows.Forms.Button();
            this.bthongke = new System.Windows.Forms.Button();
            this.bthoat = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.cMaKH = new System.Windows.Forms.ComboBox();
            this.ckDaThanhToan = new System.Windows.Forms.CheckBox();
            this.dNgayDat = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thông tin đơn hàng";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Số ĐH";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(42, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Ngày đặt";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(42, 148);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Khách hàng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(42, 188);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Tên hàng";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(515, 68);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Số lượng";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(515, 108);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Đơn giá";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(29, 269);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(157, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "Danh sách đơn hàng";
            // 
            // tSoDH
            // 
            this.tSoDH.Location = new System.Drawing.Point(161, 64);
            this.tSoDH.Name = "tSoDH";
            this.tSoDH.Size = new System.Drawing.Size(300, 26);
            this.tSoDH.TabIndex = 1;
            // 
            // tTenHang
            // 
            this.tTenHang.Location = new System.Drawing.Point(161, 184);
            this.tTenHang.Name = "tTenHang";
            this.tTenHang.Size = new System.Drawing.Size(300, 26);
            this.tTenHang.TabIndex = 4;
            // 
            // tDonGia
            // 
            this.tDonGia.Location = new System.Drawing.Point(625, 109);
            this.tDonGia.Name = "tDonGia";
            this.tDonGia.Size = new System.Drawing.Size(300, 26);
            this.tDonGia.TabIndex = 6;
            // 
            // tSoLuong
            // 
            this.tSoLuong.Location = new System.Drawing.Point(625, 65);
            this.tSoLuong.Name = "tSoLuong";
            this.tSoLuong.Size = new System.Drawing.Size(300, 26);
            this.tSoLuong.TabIndex = 7;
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
            // cMaKH
            // 
            this.cMaKH.FormattingEnabled = true;
            this.cMaKH.Location = new System.Drawing.Point(161, 140);
            this.cMaKH.Name = "cMaKH";
            this.cMaKH.Size = new System.Drawing.Size(300, 28);
            this.cMaKH.TabIndex = 14;
            // 
            // ckDaThanhToan
            // 
            this.ckDaThanhToan.AutoSize = true;
            this.ckDaThanhToan.Location = new System.Drawing.Point(625, 159);
            this.ckDaThanhToan.Name = "ckDaThanhToan";
            this.ckDaThanhToan.Size = new System.Drawing.Size(78, 24);
            this.ckDaThanhToan.TabIndex = 15;
            this.ckDaThanhToan.Text = "Đã TT";
            this.ckDaThanhToan.UseVisualStyleBackColor = true;
            // 
            // dNgayDat
            // 
            this.dNgayDat.Location = new System.Drawing.Point(161, 103);
            this.dNgayDat.Name = "dNgayDat";
            this.dNgayDat.Size = new System.Drawing.Size(295, 26);
            this.dNgayDat.TabIndex = 16;
            // 
            // frmQuanDonHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 614);
            this.Controls.Add(this.dNgayDat);
            this.Controls.Add(this.ckDaThanhToan);
            this.Controls.Add(this.cMaKH);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.bthoat);
            this.Controls.Add(this.bthongke);
            this.Controls.Add(this.bxoa);
            this.Controls.Add(this.bthem);
            this.Controls.Add(this.tSoLuong);
            this.Controls.Add(this.tDonGia);
            this.Controls.Add(this.tTenHang);
            this.Controls.Add(this.tSoDH);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmQuanDonHang";
            this.Text = "Quản lý đơn hàng - frmQuanDonHang";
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
        private System.Windows.Forms.TextBox tSoDH;
        private System.Windows.Forms.TextBox tTenHang;
        private System.Windows.Forms.TextBox tDonGia;
        private System.Windows.Forms.TextBox tSoLuong;
        private System.Windows.Forms.Button bthem;
        private System.Windows.Forms.Button bxoa;
        private System.Windows.Forms.Button bthongke;
        private System.Windows.Forms.Button bthoat;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.ComboBox cMaKH;
        private System.Windows.Forms.CheckBox ckDaThanhToan;
        private System.Windows.Forms.DateTimePicker dNgayDat;
    }
}
