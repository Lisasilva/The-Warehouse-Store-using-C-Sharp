using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Warehouse
{
    public partial class Form3 : Form
    {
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
    }
}
