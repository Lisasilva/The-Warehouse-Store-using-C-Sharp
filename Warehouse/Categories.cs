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
    public partial class Form3 : Form
    {
        OracleConnection conn; OracleCommand comm; OracleDataAdapter da; DataSet ds;
        DataTable dt; DataRow dr; int i = 0;
        public Form3()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Accessories a1 = new Accessories();
            a1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clothing cl1 = new Clothing();
            cl1.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Grocery g1 = new Grocery();
            g1.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Footwear f1 = new Footwear();   
            f1.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Electronics e1 = new Electronics(); 
            e1.Show();  
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to exit the Application?", "Exit", MessageBoxButtons.YesNoCancel);
            if (dr == DialogResult.Yes)
                //e.Cancel = true;
                Application.Exit();
        }
    }
}
