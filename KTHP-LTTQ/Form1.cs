using KTHP_LTTQ.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
            bthem.Enabled = true;
            bqua.Enabled = true;
            bxoa.Enabled = false;
            bsua.Enabled = false;

            dgv.DataSource = dtb.ReadData($"select * from VatLieu");

        }

        string tenanh = "";
        private void banh_Click(object sender, EventArgs e)
        {
            OpenFileDialog o = new OpenFileDialog();
            if (o.ShowDialog() == DialogResult.OK)
            {
                pic.Image = Image.FromFile(o.FileName); pic.SizeMode = PictureBoxSizeMode.StretchImage;
                tenanh = o.SafeFileName;
            }
        }

        private void tnhap_KeyPress(object sender, KeyPressEventArgs e)///////////////////
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;

        }

        private void bqua_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "", MessageBoxButtons.YesNo) == DialogResult.Yes) this.Close();
        }

        private void bthem_Click(object sender, EventArgs e)
        {
            if (tma.Text == "") { MessageBox.Show("Nhập đủ thông tin"); tma.Focus(); return; }
            if (tten.Text == "") { MessageBox.Show("Nhập đủ thông tin"); tten.Focus(); return; }
            if (tdvt.Text == "") { MessageBox.Show("Nhập đủ thông tin"); tdvt.Focus(); return; }
            if (tsl.Text == "") { MessageBox.Show("Nhập đủ thông tin"); tsl.Focus(); return; }
            if (tban.Text == "") { MessageBox.Show("Nhập đủ thông tin"); tban.Focus(); return; }
            if (tnhap.Text == "") { MessageBox.Show("Nhập đủ thông tin"); tnhap.Focus(); return; }
            if (tghichu.Text == "") { MessageBox.Show("Nhập đủ thông tin"); tghichu.Focus(); return; }

            DataTable dt = dtb.ReadData($@"select ma from VatLieu where ma='{tma.Text}'");
            if (dt.Rows.Count > 0) { MessageBox.Show("Trùng mã"); tma.Focus(); return; }

            dtb.ChangeData($@"insert into VatLieu values(N'{tma.Text}',N'{tten.Text}',N'{tdvt.Text}',N'{tnhap.Text}',N'{tban.Text}','{tsl.Text}',N'{tenanh}',N'{tghichu.Text}')");

            dgv.DataSource = dtb.ReadData($"select * from VatLieu");

            tma.Text = "";
            tten.Text = "";
            tdvt.Text = "";
            tnhap.Text = "";
            tban.Text = "";
            tsl.Text = "";
            tghichu.Text = "";
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tma.Text = dgv.CurrentRow.Cells[0].Value.ToString();
            tten.Text = dgv.CurrentRow.Cells[1].Value.ToString();
            tdvt.Text = dgv.CurrentRow.Cells[2].Value.ToString();
            tnhap.Text = dgv.CurrentRow.Cells[3].Value.ToString();
            tban.Text = dgv.CurrentRow.Cells[4].Value.ToString();
            tsl.Text = dgv.CurrentRow.Cells[5].Value.ToString();
            pic.Image = Image.FromFile(Application.StartupPath + "\\Images\\" + dgv.CurrentRow.Cells[6].Value.ToString()); pic.SizeMode = PictureBoxSizeMode.StretchImage;
            tghichu.Text = dgv.CurrentRow.Cells[7].Value.ToString();

            bxoa.Enabled = true;
            bsua.Enabled = true;
        }

        private void bsua_Click(object sender, EventArgs e)
        {
            dtb.ChangeData($@"
                update VatLieu set 
                ten= '{tten.Text}',
                dvt= '{tdvt.Text}',
                nhap= '{tnhap.Text}',
                ban= '{tban.Text}',
                sl= '{tsl.Text}',
                anh= '{tenanh}',
                ghichu= '{tghichu.Text}'
                where ma='{tma.Text}'
                ");

            dgv.DataSource = dtb.ReadData($"select * from VatLieu");


            tma.Text = "";
            tten.Text = "";
            tdvt.Text = "";
            tnhap.Text = "";
            tban.Text = "";
            tsl.Text = "";
            pic.Image = null; /////////////////////////
            tghichu.Text = "";

            bthem.Enabled = true;
            bxoa.Enabled = false;
            bsua.Enabled = false;
        }

        
    }
}
