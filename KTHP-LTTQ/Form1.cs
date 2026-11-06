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
    }
}
