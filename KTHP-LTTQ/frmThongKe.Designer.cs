namespace KTHP_LTTQ
{
    partial class frmThongKe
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
            this.cbtl = new System.Windows.Forms.ComboBox();
            this.btimkiem = new System.Windows.Forms.Button();
            this.bxuat = new System.Windows.Forms.Button();
            this.bdong = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.lsosv = new System.Windows.Forms.Label();
            this.ltonghb = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Điều kiện tìm kiếm";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Loại SP";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(29, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Kết quả";
            // 
            // cbtl
            // 
            this.cbtl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbtl.FormattingEnabled = true;
            this.cbtl.Location = new System.Drawing.Point(125, 65);
            this.cbtl.Name = "cbtl";
            this.cbtl.Size = new System.Drawing.Size(250, 28);
            this.cbtl.TabIndex = 1;
            // 
            // btimkiem
            // 
            this.btimkiem.Location = new System.Drawing.Point(420, 63);
            this.btimkiem.Name = "btimkiem";
            this.btimkiem.Size = new System.Drawing.Size(110, 32);
            this.btimkiem.TabIndex = 2;
            this.btimkiem.Text = "Tìm kiếm";
            this.btimkiem.UseVisualStyleBackColor = true;
            this.btimkiem.Click += new System.EventHandler(this.btimkiem_Click);
            // 
            // bxuat
            // 
            this.bxuat.Location = new System.Drawing.Point(550, 63);
            this.bxuat.Name = "bxuat";
            this.bxuat.Size = new System.Drawing.Size(140, 32);
            this.bxuat.TabIndex = 3;
            this.bxuat.Text = "Xuất báo cáo";
            this.bxuat.UseVisualStyleBackColor = true;
            this.bxuat.Click += new System.EventHandler(this.bxuat_Click);
            // 
            // bdong
            // 
            this.bdong.Location = new System.Drawing.Point(710, 63);
            this.bdong.Name = "bdong";
            this.bdong.Size = new System.Drawing.Size(90, 32);
            this.bdong.TabIndex = 4;
            this.bdong.Text = "Đóng";
            this.bdong.UseVisualStyleBackColor = true;
            this.bdong.Click += new System.EventHandler(this.bdong_Click);
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(46, 145);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersWidth = 62;
            this.dgv.RowTemplate.Height = 28;
            this.dgv.Size = new System.Drawing.Size(879, 230);
            this.dgv.TabIndex = 5;
            // 
            // lsosv
            // 
            this.lsosv.AutoSize = true;
            this.lsosv.Location = new System.Drawing.Point(46, 395);
            this.lsosv.Name = "lsosv";
            this.lsosv.Size = new System.Drawing.Size(120, 20);
            this.lsosv.TabIndex = 6;
            this.lsosv.Text = "Số sản phẩm: 0";
            // 
            // ltonghb
            // 
            this.ltonghb.AutoSize = true;
            this.ltonghb.Location = new System.Drawing.Point(400, 395);
            this.ltonghb.Name = "ltonghb";
            this.ltonghb.Size = new System.Drawing.Size(131, 20);
            this.ltonghb.TabIndex = 7;
            this.ltonghb.Text = "Tổng giá trị tồn: 0";
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 444);
            this.Controls.Add(this.ltonghb);
            this.Controls.Add(this.lsosv);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.bdong);
            this.Controls.Add(this.bxuat);
            this.Controls.Add(this.btimkiem);
            this.Controls.Add(this.cbtl);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thống kê sách - frmThongKe";
            this.Load += new System.EventHandler(this.frmThongKe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbtl;
        private System.Windows.Forms.Button btimkiem;
        private System.Windows.Forms.Button bxuat;
        private System.Windows.Forms.Button bdong;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label lsosv;
        private System.Windows.Forms.Label ltonghb;
    }
}
