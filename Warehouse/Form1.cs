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

    public partial class Form1 : Form
    {
        public static string SetValueForText1 = "";
        public static string Op1 = "";
        public static string Op2 = "";

        OracleConnection conn; OracleCommand comm; OracleDataAdapter da; DataSet ds;
        DataTable dt; DataRow dr; int i = 0;
        public Form1()
        {
            InitializeComponent();
            textBox2.PasswordChar = '*';

        }
        public void connect1()
        {
            String oradb = "Data Source=DESKTOP-GGTUR5C;User ID=system;Password=password";
            conn = new OracleConnection(oradb); // C#
            conn.Open();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.Show();
        }

        /*public bool isUserExist(string username, string password)
        {
            try
            {
                string connstring = "Data Source=DESKTOP-GGTUR5C;User ID=system;Password=password;";
                string statementcmd = "SELECT * FROM User1 Where username=@username";

                OracleConnection conn = new OracleConnection(connstring);
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;
                cmd.CommandText = statementcmd;
                cmd.Parameters.Add("@username", username);
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                    OracleDataReader reader = cmd.ExecuteReader();

                    if (!reader.HasRows)
                    { MessageBox.Show("User Name Not Found"); }

                    if (!password.Equals(reader["u_password"].ToString()))
                        MessageBox.Show("Incorrect Password");
                    reader.Close();
                }
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }

        }*/
    

    private void button1_Click(object sender, EventArgs e)
        {
            SetValueForText1 = textBox1.Text;
            Op1 = textBox1.Text;
            Op2 = textBox2.Text;
            connect1();
            comm = new OracleCommand();
            comm.CommandText = "select * from User1;";
            comm.CommandType = CommandType.Text;
            ds = new DataSet();
            da = new OracleDataAdapter(comm.CommandText, conn);
            da.Fill(ds, "User1");
            dt = ds.Tables["User1"];
            int t = dt.Rows.Count;
            Boolean found = false;
            for (i = 0; i < t; i++)
            {
                dr = dt.Rows[i];
                if (dr["username"].ToString() == Op1 && dr["u_password"].ToString() == Op2)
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
                Form3 frm3 = new Form3();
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

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to exit the Application?", "Exit", MessageBoxButtons.YesNoCancel);
            if (dr == DialogResult.Yes)
//e.Cancel = true;
                Application.Exit();
        }
    }
}
