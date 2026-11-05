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
    }
}
