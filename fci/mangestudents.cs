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
    public partial class mangestudents : Form
    {
        public mangestudents()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //private void btnregistration_Click(object sender, EventArgs e)
        //{

        //}

        private void btnadd_Click(object sender, EventArgs e)
        {
            add adform = new add();
            this.Hide();
            adform.ShowDialog();
            this.Show();

        }

        private void search_Click(object sender, EventArgs e)
        {
            search adform = new search();
            this.Hide();
            adform.ShowDialog();
            this.Show();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            delete adform = new delete();
            this.Hide();
            adform.ShowDialog();
            this.Show();
        }

        private void update_Click(object sender, EventArgs e)
        {
            update adform = new update();
            this.Hide();
            adform.ShowDialog();
            this.Show();
        }
    }
}
