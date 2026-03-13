using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;
using System.Configuration;

using Oracle.DataAccess.Types;

namespace Warehouse
{
    public partial class Cart : Form
    {

        OracleConnection conn; OracleCommand comm; OracleDataAdapter da; DataSet DataSet1
            ;
        DataTable dt; DataRow dr; int i = 0;
        public Cart()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 frm = new Form3();
            frm.Show();
        }

        public void connect1()
        {
            String oradb = "Data Source=DESKTOP-GGTUR5C;User ID=system;Password=password";
            conn = new OracleConnection(oradb); // C#
            //conn.Open();
        }

        private void Cart_Load(object sender, EventArgs e)
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to exit the Application?", "Exit", MessageBoxButtons.YesNoCancel);
            if (dr == DialogResult.Yes)
                //e.Cancel = true;
                Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            connect1();
            comm = new OracleCommand();

            comm.CommandText = "select * from cart";
            comm.CommandType = CommandType.Text;
            DataSet1 = new DataSet();
            da = new OracleDataAdapter(comm.CommandText, conn);
            da.Fill(DataSet1, "cart");
            dt = DataSet1.Tables["cart"];
            //int t = dt.Rows.Count;
            //dr = dt.Rows[i];
            
            dataGridView1.DataSource = DataSet1;
            dataGridView1.DataMember = "cart";
            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 frm = new Form4();
            frm.Show();
        }
    }
    
}

    

