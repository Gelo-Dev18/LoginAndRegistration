using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginAndRegistration
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        //bool expand = false;
        //private void timer1_Tick(object sender, EventArgs e)
        //{
        //    if (expand == false)
        //    {
        //        d.Height += 15;
        //        if (d.Height >= d.MaximumSize.Height)
        //        {
        //            timer1.Stop();
        //            expand = true;
        //        }
        //        else
        //        {
        //            d.Height -= 15;
        //            if (d.Height <= d.MaximumSize.Height)
        //            {
        //                timer1.Stop();
        //                expand = true;
        //            }
        //        }
        //    }
        //}

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to Logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question); 
            
            if(result == DialogResult.Yes)
            {
                this.Hide();
                new Login().Show();
            }
            else
            {
                // exit MessageBox.Show();
            }
        }
    }
}
