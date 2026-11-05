using KTHP_LTTQ.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KTHP_LTTQ
{
    public partial class Form1 : Form
    {
        DataProcessing dtb = new DataProcessing();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 2.1
            cboPhongBan.DataSource = dtb.ReadData("select phongban from tblNhanVien");
            cboPhongBan.DisplayMember = "phongban";

            // 2.2
            bsua.Enabled = false;
            bxoa.Enabled = false;

            // 2.3
            dgv.DataSource=dtb.ReadData("select * from tblNhanVien");

            // 2.4
            lchao.Text = "Xin chào: Tuấn Anh";
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 3.1
            tma.Text = dgv.CurrentRow.Cells[0].Value.ToString();
            tten.Text = dgv.CurrentRow.Cells[1].Value.ToString();
            tsdt.Text = dgv.CurrentRow.Cells[2].Value.ToString();
            if (dgv.CurrentRow.Cells[3].Value.ToString()=="nam") rbnam.Checked = true; else rbnu.Checked = true;
            tLuong.Text = dgv.CurrentRow.Cells[5].Value.ToString();
            pic.Image = Image.FromFile(Application.StartupPath + "\\Images\\" + dgv.CurrentRow.Cells[6].Value.ToString()+".png"); pic.SizeMode = PictureBoxSizeMode.StretchImage;

            // 3.2
            bsua.Enabled = true;
            bxoa.Enabled = true;
            bthem.Enabled = false;

        }

        // 4
        string tenAnh = "";
        private void banh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pic.Image = Image.FromFile(ofd.FileName) pic.SizeMode = PictureBoxSizeMode.StretchImage;
                tenAnh = ofd.SafeFileName;
            }
        }

        private void bthem_Click(object sender, EventArgs e)
        {
            // 4.1
            if (tma.Text == "" ){ MessageBox.Show("Vui lòng nhập"); tma.Focus(); return; }
            if (tten.Text == "" ){ MessageBox.Show("Vui lòng nhập"); tten.Focus(); return; }
            if (rbnam.Checked==false && rbnu.Checked == false) { MessageBox.Show("Vui lòng nhập"); return; }
            if (tLuong.Text == "" ){ MessageBox.Show("Vui lòng nhập"); tLuong.Focus(); return; }

            // 4.2
            DataTable dt = dtb.ReadData("SELECT * FROM tblNhanVien WHERE MaNV = N'" + tma.Text + "'");
            if (dt.Rows.Count > 0){ MessageBox.Show("Mã nhân viên đã tồn tại"); tma.Focus(); return; }

            // 4.3
            string gt = rbnam.Checked ? "nam" : "nữ";
            string sql = $"INSERT INTO tblNhanVien VALUES (N'{tma.Text}', N'{tten.Text}', N'{tsdt.Text}', N'{gt}', N'{cboPhongBan.Text}', {tLuong.Text}, N'{tenAnh}', N'{tma.Text}')";

            dtb.ChangeData(sql);
            dgv.DataSource = dtb.ReadData("SELECT * FROM tblNhanVien");

        }
    }
}
