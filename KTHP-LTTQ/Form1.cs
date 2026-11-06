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
        DataProcessing d = new DataProcessing();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            bthem.Enabled = true;
            bthoat.Enabled = true;
            bsua.Enabled = false;
            bxoa.Enabled = false;

            dgv.DataSource = d.ReadData("select * from CongViec");
        }

        private void tluong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(char.IsDigit(e.KeyChar) == false && char.IsControl(e.KeyChar) == false) e.Handled = true;
        }

        private void bthoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "", MessageBoxButtons.YesNo) == DialogResult.Yes) this.Close();
        }

        private void bthem_Click(object sender, EventArgs e)
        {
            if (tma.Text == "") { MessageBox.Show("Nhập thiếu thông tin");tma.Focus();return; }
            if (tten.Text == "") { MessageBox.Show("Nhập thiếu thông tin"); tten.Focus(); return; }
            if (tluong.Text == "") { MessageBox.Show("Nhập thiếu thông tin"); tluong.Focus(); return; }

            DataTable dt = d.ReadData($"select ma from CongViec where ma='{tma.Text}'");
            if (dt.Rows.Count > 0) { MessageBox.Show("Trùng mã"); tma.Focus(); return; }

            d.ChangeData($@"insert into CongViec values(N'{tma.Text}',N'{tten.Text}','{tluong.Text}')");

            dgv.DataSource = d.ReadData("select * from CongViec");

            tma.Text = "";
            tten.Text = "";
            tluong.Text = "";

        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tma.Text = dgv.CurrentRow.Cells[0].Value.ToString();
            tten.Text = dgv.CurrentRow.Cells[1].Value.ToString();
            tluong.Text = dgv.CurrentRow.Cells[2].Value.ToString();

            bsua.Enabled = true;
            bxoa.Enabled = true;
        }

        private void bxoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa không?", "", MessageBoxButtons.YesNo) == DialogResult.No) return;

            d.ChangeData($"delete from CongViec where ma='{tma.Text}'");

            dgv.DataSource = d.ReadData("select * from CongViec");

            tma.Text = "";
            tten.Text = "";
            tluong.Text = "";

            bthem.Enabled = true;
            bsua.Enabled = false;
            bxoa.Enabled = false;
        }
    }
}
