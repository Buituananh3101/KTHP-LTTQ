namespace KTHP_LTTQ
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.pic = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tma = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tten = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tdvt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tnhap = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tban = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tghichu = new System.Windows.Forms.TextBox();
            this.banh = new System.Windows.Forms.Button();
            this.bthem = new System.Windows.Forms.Button();
            this.bsua = new System.Windows.Forms.Button();
            this.bxoa = new System.Windows.Forms.Button();
            this.bqua = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.tsl = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.banh);
            this.groupBox1.Controls.Add(this.tghichu);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.tsl);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.tban);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.tnhap);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.tdvt);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.tten);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.tma);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.pic);
            this.groupBox1.Location = new System.Drawing.Point(28, 32);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(925, 321);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin vật liệu";
            // 
            // dgv
            // 
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(28, 376);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersWidth = 51;
            this.dgv.RowTemplate.Height = 24;
            this.dgv.Size = new System.Drawing.Size(925, 192);
            this.dgv.TabIndex = 1;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // 
            // pic
            // 
            this.pic.Location = new System.Drawing.Point(567, 39);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(311, 150);
            this.pic.TabIndex = 0;
            this.pic.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Mã vật liệu";
            // 
            // tma
            // 
            this.tma.Location = new System.Drawing.Point(168, 37);
            this.tma.Name = "tma";
            this.tma.Size = new System.Drawing.Size(249, 22);
            this.tma.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tên vật liệu";
            // 
            // tten
            // 
            this.tten.Location = new System.Drawing.Point(168, 89);
            this.tten.Name = "tten";
            this.tten.Size = new System.Drawing.Size(249, 22);
            this.tten.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 143);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "Đơn vị tính";
            // 
            // tdvt
            // 
            this.tdvt.Location = new System.Drawing.Point(168, 140);
            this.tdvt.Name = "tdvt";
            this.tdvt.Size = new System.Drawing.Size(249, 22);
            this.tdvt.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(26, 190);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Giá nhập";
            // 
            // tnhap
            // 
            this.tnhap.Location = new System.Drawing.Point(168, 187);
            this.tnhap.Name = "tnhap";
            this.tnhap.Size = new System.Drawing.Size(249, 22);
            this.tnhap.TabIndex = 2;
            this.tnhap.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tnhap_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(26, 234);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "Giá bán";
            // 
            // tban
            // 
            this.tban.Location = new System.Drawing.Point(168, 231);
            this.tban.Name = "tban";
            this.tban.Size = new System.Drawing.Size(249, 22);
            this.tban.TabIndex = 2;
            this.tban.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tnhap_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(487, 237);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 16);
            this.label6.TabIndex = 1;
            this.label6.Text = "Ghi chú";
            // 
            // tghichu
            // 
            this.tghichu.Location = new System.Drawing.Point(567, 234);
            this.tghichu.Multiline = true;
            this.tghichu.Name = "tghichu";
            this.tghichu.Size = new System.Drawing.Size(311, 65);
            this.tghichu.TabIndex = 2;
            // 
            // banh
            // 
            this.banh.Location = new System.Drawing.Point(473, 40);
            this.banh.Name = "banh";
            this.banh.Size = new System.Drawing.Size(70, 39);
            this.banh.TabIndex = 3;
            this.banh.Text = "ảnh";
            this.banh.UseVisualStyleBackColor = true;
            this.banh.Click += new System.EventHandler(this.banh_Click);
            // 
            // bthem
            // 
            this.bthem.Location = new System.Drawing.Point(267, 592);
            this.bthem.Name = "bthem";
            this.bthem.Size = new System.Drawing.Size(70, 39);
            this.bthem.TabIndex = 3;
            this.bthem.Text = "Thêm";
            this.bthem.UseVisualStyleBackColor = true;
            this.bthem.Click += new System.EventHandler(this.bthem_Click);
            // 
            // bsua
            // 
            this.bsua.Location = new System.Drawing.Point(400, 592);
            this.bsua.Name = "bsua";
            this.bsua.Size = new System.Drawing.Size(70, 39);
            this.bsua.TabIndex = 3;
            this.bsua.Text = "Sửa";
            this.bsua.UseVisualStyleBackColor = true;
            this.bsua.Click += new System.EventHandler(this.bsua_Click);
            // 
            // bxoa
            // 
            this.bxoa.Location = new System.Drawing.Point(533, 592);
            this.bxoa.Name = "bxoa";
            this.bxoa.Size = new System.Drawing.Size(70, 39);
            this.bxoa.TabIndex = 3;
            this.bxoa.Text = "Xóa ";
            this.bxoa.UseVisualStyleBackColor = true;
            // 
            // bqua
            // 
            this.bqua.Location = new System.Drawing.Point(666, 592);
            this.bqua.Name = "bqua";
            this.bqua.Size = new System.Drawing.Size(70, 39);
            this.bqua.TabIndex = 3;
            this.bqua.Text = "Bỏ qua";
            this.bqua.UseVisualStyleBackColor = true;
            this.bqua.Click += new System.EventHandler(this.bqua_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(26, 280);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 16);
            this.label7.TabIndex = 1;
            this.label7.Text = "Số lượng";
            // 
            // tsl
            // 
            this.tsl.Location = new System.Drawing.Point(168, 277);
            this.tsl.Name = "tsl";
            this.tsl.Size = new System.Drawing.Size(249, 22);
            this.tsl.TabIndex = 2;
            this.tsl.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tnhap_KeyPress);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 653);
            this.Controls.Add(this.bqua);
            this.Controls.Add(this.bxoa);
            this.Controls.Add(this.bsua);
            this.Controls.Add(this.bthem);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button banh;
        private System.Windows.Forms.TextBox tghichu;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tban;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tnhap;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tdvt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tten;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tma;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pic;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Button bthem;
        private System.Windows.Forms.Button bsua;
        private System.Windows.Forms.Button bxoa;
        private System.Windows.Forms.Button bqua;
        private System.Windows.Forms.TextBox tsl;
        private System.Windows.Forms.Label label7;
    }
}

