using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace fci
{
    public partial class search : Form
    {
        public search()
        {
            InitializeComponent();
        }

        private void search_Load(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("data source=moustafa-pc\\posnewinstance;initial catalog=fci-minia;integrated security=true;MultipleActiveResultSets=true");
            SqlCommand cmd1 = new SqlCommand("select * from students where name='"+textBox1.Text+"'", con);
            con.Open();
            SqlDataReader dr = cmd1.ExecuteReader();
            if (dr.Read())
            {
                panel1.Visible = true;
                textBox2.Text = dr[2].ToString();
                textBox3.Text = dr[3].ToString();
                SqlCommand cmd2 = new SqlCommand("select deptname from departments where deptid='" + Convert.ToInt32(dr[4]) + "'", con);
                textBox4.Text = cmd2.ExecuteScalar().ToString();
            }
            else
            {
                label5.Visible = true;
                label5.Text = "لا يوجد طالب بهذا الاسم";
                
            }
            con.Close();
        }
    }
}
