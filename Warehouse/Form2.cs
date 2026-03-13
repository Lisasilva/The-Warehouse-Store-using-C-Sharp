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
    public partial class Form2 : Form
    {
        OracleConnection conn; OracleCommand comm; OracleDataAdapter da; DataSet ds;
        DataTable dt; DataRow dr; int i = 0;

        public static string Op1 = "";
        public static string Op2 = "";
        public Form2()
        {
            InitializeComponent();
            textBox2.PasswordChar = '*';
        }

        private void Form2_Load(object sender, EventArgs e)
        {
        }

        public void connect1()
        {
            String oradb = "Data Source=DESKTOP-GGTUR5C;User ID=system;Password=password";
            conn = new OracleConnection(oradb); // C#
            conn.Open();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to exit the Application?", "Exit", MessageBoxButtons.YesNoCancel);
            if (dr == DialogResult.Yes)
                //e.Cancel = true;
                Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Op1 = textBox1.Text;
            Op2 = textBox2.Text;
            connect1();
            comm = new OracleCommand();
            comm.CommandText = "select * from employee;";
            comm.CommandType = CommandType.Text;
            ds = new DataSet();
            da = new OracleDataAdapter(comm.CommandText, conn);
            da.Fill(ds, "employee");
            dt = ds.Tables["employee"];
            int t = dt.Rows.Count;
            Boolean found = false;
            for (i = 0; i < t; i++)
            {
                dr = dt.Rows[i];
                if (dr["emp_name"].ToString() == Op1 && dr["emp_password"].ToString() == Op2)
                {
                    found = true;
                    break;
                }
                else
                {
                    found = false;
                }
            }
            if (found)
            {
                Inventory frm3 = new Inventory();
                frm3.Show();
            }
            else
            {
                MessageBox.Show("Invalid credentials");
                textBox1.Text = "";
                textBox2.Text = "";
            }
            conn.Close();

        }
    }
}
