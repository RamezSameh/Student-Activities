using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fci
{
    public partial class add : Form
    {
        public add()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void add_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("data source=moustafa-pc\\posnewinstance;initial catalog=fci-minia;integrated security=true");
            SqlCommand cmd = new SqlCommand("select deptname from departments", con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0].ToString());
            }
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
          if( MessageBox.Show("تريد الخروج دون حفظ البيانات؟", "تحذير", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)== DialogResult.OK)
              this.Close();
         }

        private void btnadd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("data source=moustafa-pc\\posnewinstance;initial catalog=fci-minia;integrated security=true");
            SqlCommand cmd1 = new SqlCommand("select deptid from departments where deptname='"+comboBox1.Text+"' ", con);
            con.Open();
            int deptid = Convert.ToInt32(cmd1.ExecuteScalar());
            con.Close();
            SqlCommand cmd2 = new SqlCommand("insert into students values('" + textBox1.Text + "','" + textBox1.Text + "','" + dateTimePicker1.Value + "','" + deptid + "')", con);
            con.Open();
            int i=cmd2.ExecuteNonQuery();
            if (i > 0)
            {
                MessageBox.Show("تمت اضافة الطالب بنجاح");
            }
            else
                MessageBox.Show("فشلت عملية اضافة الطالب ");
            con.Close();
        }

      
    }
}
