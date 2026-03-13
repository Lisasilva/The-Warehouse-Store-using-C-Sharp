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
    public partial class Footwear : Form
    {
        OracleConnection conn; OracleCommand comm; OracleDataAdapter da; DataSet ds;
        DataTable dt; DataRow dr; int i = 0;
        public Footwear()
        {
            InitializeComponent();
        }

        public void connect1()
        {
            String oradb = "Data Source=DESKTOP-GGTUR5C;User ID=system;Password=password";
            conn = new OracleConnection(oradb); // C#
            conn.Open();
        }
        private void button9_Click(object sender, EventArgs e)
        {
            Form3 frm = new Form3();
            frm.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Cart frm = new Cart();
            frm.Show();
        }

        private void Footwear_Load(object sender, EventArgs e)
        {
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM footwear WHERE prod_id = 'F01'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM footwear WHERE prod_id = 'F02'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM footwear WHERE prod_id = 'F03'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM footwear WHERE prod_id = 'F04'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM footwear WHERE prod_id = 'F05'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM footwear WHERE prod_id = 'F06'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }
    }
}
