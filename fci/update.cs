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
    public partial class update : Form
    {
        
        public update()
        {
            InitializeComponent();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("data source=moustafa-pc\\posnewinstance;initial catalog=fci-minia;integrated security=true;MultipleActiveResultSets=true");
            SqlCommand cmd1 = new SqlCommand("select * from students where name='" + textBox1.Text + "'", con);
            con.Open();
            SqlDataReader dr = cmd1.ExecuteReader();
            if (dr.Read())
            {
                panel1.Visible = true;
                textBox2.Text = dr[2].ToString();
                dateTimePicker1.Value = Convert.ToDateTime(dr[3]);
                SqlCommand cmd2 = new SqlCommand("select deptid,deptname from departments", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd2);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox1.DataSource = dt;
                comboBox1.ValueMember="deptid";
                comboBox1.DisplayMember = "deptname";
                comboBox1.SelectedValue = dr[4];
                //comboBox1.SelectedText = dr[4].ToString();
             }
            else
            {
                MessageBox.Show("لايوجد طالب بهذا الاسم");
                  
            }
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("data source=moustafa-pc\\posnewinstance;initial catalog=fci-minia;integrated security=true;MultipleActiveResultSets=true");
            SqlCommand cmd = new SqlCommand("update students set address='"+textBox2.Text+"',birthdate='"+dateTimePicker1.Value+"',deptid='"+comboBox1.SelectedValue+"' where name='"+textBox1.Text+"'", con);
            con.Open();
            int rowseffected = cmd.ExecuteNonQuery();
            if (rowseffected > 0)
            {
                MessageBox.Show("تم التعديل بنجاح");
                panel1.Visible = false;
            }
            else
                MessageBox.Show("لم تتم عملية التحديث");
            con.Close();
        }

    }
}
