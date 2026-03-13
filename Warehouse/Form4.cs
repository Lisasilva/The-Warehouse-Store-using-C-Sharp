using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

using Oracle.DataAccess.Types;

namespace Warehouse
{
    public partial class Form4 : Form
    {
        OracleConnection conn; OracleCommand comm; OracleDataAdapter da; DataSet ds;
        DataTable dt; DataRow dr; int i = 0;
        public Form4()
        {
            InitializeComponent();
        }
        public void connect1()
        {
            String oradb = "Data Source=DESKTOP-GGTUR5C;User ID=system;Password=password";
            conn = new OracleConnection(oradb); // C#
            conn.Open();
        }
        private void Form4_Load(object sender, EventArgs e)
        {
            textBox1.Text = Form1.SetValueForText1;

            connect1();
            comm = new OracleCommand(); 
            comm.CommandText = "select address from user1 where username='" + textBox1.Text + "'";
            comm.CommandType = CommandType.Text;
            ds = new DataSet();
            da = new OracleDataAdapter(comm.CommandText, conn);
            da.Fill(ds, "user1");
            dt = ds.Tables["user1"]; 
            dr = dt.Rows[i];
            textBox2.Text = dr["address"].ToString(); 
            conn.Close();

            textBox3.Text = DateTime.Now.ToString("dd-MM-yyyy");
            var addedDate = DateTime.Now.Date.AddDays(10);
            textBox4.Text = addedDate.ToString("dd-MM-yyyy");
            
            connect1();
            comm = new OracleCommand();
            comm.CommandText = "select sum(total_price) as total from cart";
            comm.CommandType = CommandType.Text;
            ds = new DataSet();
            da = new OracleDataAdapter(comm.CommandText, conn);
            da.Fill(ds, "cart");
            dt = ds.Tables["cart"]; 
            dr = dt.Rows[i];
            textBox6.Text = dr["total"].ToString();
            conn.Close();

            connect1();
            comm = new OracleCommand();
            comm.CommandText = "SELECT courier_service FROM (SELECT courier_service FROM courier ORDER BY dbms_random.value) WHERE rownum = 1";
            comm.CommandType = CommandType.Text;
            ds = new DataSet();
            da = new OracleDataAdapter(comm.CommandText, conn);
            da.Fill(ds, "courier");
            dt = ds.Tables["courier"];
            dr = dt.Rows[i];
            textBox5.Text = dr["courier_service"].ToString();
            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to exit the Application?", "Exit", MessageBoxButtons.YesNoCancel);
            if (dr == DialogResult.Yes)
//e.Cancel = true;
                 Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            connect1();
            comm = new OracleCommand();
            comm.CommandText = "truncate table cart";
            comm.CommandType = CommandType.Text;
            ds = new DataSet();
            da = new OracleDataAdapter(comm.CommandText, conn);
            da.Fill(ds, "cart");
            dt = ds.Tables["cart"];
            //dr = dt.Rows[i];
            conn.Close();
            MessageBox.Show("Order successfully placed.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Cart frm = new Cart();
            frm.Show();
        }
    }
}
