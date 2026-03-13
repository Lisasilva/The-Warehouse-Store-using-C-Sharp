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
    public partial class Grocery : Form
    {
        OracleConnection conn; OracleCommand comm; OracleDataAdapter da; DataSet ds;
        DataTable dt; DataRow dr; int i = 0;
        public Grocery()
        {
            InitializeComponent();
        }
        public void connect1()
        {
            String oradb = "Data Source=DESKTOP-GGTUR5C;User ID=system;Password=password";
            conn = new OracleConnection(oradb); // C#
            conn.Open();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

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

        private void Grocery_Load(object sender, EventArgs e)
        {
        }

        private void button10_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to exit the Application?", "Exit", MessageBoxButtons.YesNoCancel);
            if (dr == DialogResult.Yes)
                //e.Cancel = true;
                Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM grocery WHERE prod_id = 'G01'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM grocery WHERE prod_id = 'G02'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM grocery WHERE prod_id = 'G03'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM grocery WHERE prod_id = 'G04'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM grocery WHERE prod_id = 'G05'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            connect1();
            OracleCommand cm = new OracleCommand();
            cm.Connection = conn;
            cm.CommandText = "INSERT INTO cart (prod_id, p_name, total_price) SELECT prod_id, p_name, price FROM grocery WHERE prod_id = 'G06'";
            cm.CommandType = CommandType.Text;
            cm.ExecuteNonQuery(); MessageBox.Show("Added Item to Cart.");
            conn.Close();
        }
    }
}
