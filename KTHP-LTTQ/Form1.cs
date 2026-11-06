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

        private void banh_Click(object sender, EventArgs e)
        {
            OpenFileDialog o = new OpenFileDialog();

        }
    }
}
