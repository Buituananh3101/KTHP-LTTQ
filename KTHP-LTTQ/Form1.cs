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
            cboPhongBan.Items.Add("Kế toán");
            cboPhongBan.Items.Add("Thu ngân");
            cboPhongBan.Items.Add("Bảo vệ");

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
            cboPhongBan.Text = dgv.CurrentRow.Cells[4].Value.ToString();
            tLuong.Text = dgv.CurrentRow.Cells[5].Value.ToString();
            pic.Image = Image.FromFile(Application.StartupPath + "\\Images\\" + dgv.CurrentRow.Cells[6].Value.ToString()); pic.SizeMode = PictureBoxSizeMode.StretchImage;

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
                pic.Image = Image.FromFile(ofd.FileName); pic.SizeMode = PictureBoxSizeMode.StretchImage;
                tenAnh = ofd.SafeFileName;
            }
        }

        private void bthem_Click(object sender, EventArgs e)
        {
            // 5.1
            if (tma.Text == "" ){ MessageBox.Show("Vui lòng nhập"); tma.Focus(); return; }
            if (tten.Text == "" ){ MessageBox.Show("Vui lòng nhập"); tten.Focus(); return; }
            if (rbnam.Checked==false && rbnu.Checked == false) { MessageBox.Show("Vui lòng nhập"); return; }
            if (tLuong.Text == "" ){ MessageBox.Show("Vui lòng nhập"); tLuong.Focus(); return; }

            // 5.2
            DataTable dt = dtb.ReadData($"SELECT * FROM tblNhanVien WHERE MaNV = N'{tma.Text}'");
            if (dt.Rows.Count > 0){ MessageBox.Show("Mã nhân viên đã tồn tại"); tma.Focus(); return; }

            // 5.3
            string gt = rbnam.Checked ? "nam" : "nữ";
            string sql = $@"INSERT INTO tblNhanVien 
                            VALUES (N'{tma.Text}', N'{tten.Text}', N'{tsdt.Text}', N'{gt}', N'{cboPhongBan.Text}', {tLuong.Text}, N'{tenAnh}', N'{tma.Text}')";
            dtb.ChangeData(sql);

            // 5.4
            dgv.DataSource = dtb.ReadData("SELECT * FROM tblNhanVien");

        }

        private void bsua_Click(object sender, EventArgs e)
        {
            // 6.1
            string gt = rbnam.Checked ? "Nam" : "Nữ";
            string sql = $@"UPDATE tblNhanVien SET 
                                TenNV = N'{tten.Text}', 
                                SoDT = N'{tsdt.Text}', 
                                GioiTinh = N'{gt}', 
                                PhongBan = N'{cboPhongBan.Text}', 
                                MucLuong = {tLuong.Text}, 
                                Anh = N'{tenAnh}' 
                            WHERE MaNV = N'{tma.Text}'";
            dtb.ChangeData(sql);

            // 6.2
            dgv.DataSource = dtb.ReadData("SELECT * FROM tblNhanVien");

            // 6.3
            tma.Text = "";
            tten.Text = "";
            tsdt.Text = "";
            tLuong.Text = "";
            cboPhongBan.Text = "";
            rbnam.Checked = false; rbnu.Checked = false;
            pic.Image = null;
            tenAnh = "";

            // 6.4
            bsua.Enabled = false;
            bxoa.Enabled = false;
            bthem.Enabled = true;
        }

        private void bxoa_Click(object sender, EventArgs e)
        {
            // 7.1
            if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.No) return;

            // 7.2
            string sql = $@"DELETE FROM tblNhanVien WHERE MaNV = N'{tma.Text}'";
            dtb.ChangeData(sql);

            // 7.3. Hiển thị lại 
            dgv.DataSource = dtb.ReadData("SELECT * FROM tblNhanVien");

            // 7.4. Xóa trắng 
            tma.Text = "";
            tten.Text = "";
            tsdt.Text = "";
            tLuong.Text = "";
            cboPhongBan.Text = "";
            rbnam.Checked = false; rbnu.Checked = false;
            pic.Image = null;
            tenAnh = "";

            // 7.5
            bsua.Enabled = false;
            bxoa.Enabled = false;
            bthem.Enabled = true;
        }
    }
}
