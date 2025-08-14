using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fci
{
    public partial class homefom : Form
    {
        public homefom()
        {
            InitializeComponent();
        }

        private void btnstdmanage_Click(object sender, EventArgs e)
        {
            mangestudents ms = new mangestudents();
            this.Hide();
            ms.ShowDialog();
            this.Show();
        }

        private void deptmange_Click(object sender, EventArgs e)
        {
            departmentmange dm = new departmentmange();
            this.Hide();
            dm.ShowDialog();
            this.Show();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
