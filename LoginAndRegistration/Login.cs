using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace LoginAndRegistration
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection("Data Source=GELO-THE-POGI\\SQLEXPRESS;Initial Catalog=LoginRegister;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter dataAdapter = new SqlDataAdapter();
        private void gotoRegisterBtn_Click(object sender, EventArgs e)
        {
            new formRegister().Show();
            this.Hide();
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Close the entire program
            //this.Close(); // close only one form
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            con.Open();
            string queryLogin = "SELECT * FROM userTable WHERE username = '" + usernameText.Text + "' and password = '" + passwordText.Text + "' ";
            cmd = new SqlCommand(queryLogin, con);
            SqlDataReader dataReader = cmd.ExecuteReader();

            if (dataReader.Read() == true)
            {
                new dashboard().Show();
                this.Hide();
            }else if (usernameText.Text == "" && passwordText.Text == "")
            {
                MessageBox.Show("Please fill up Username and Password field", "Textbox is empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            else
            {
                MessageBox.Show("Invalid username or password", "Incorrect!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                usernameText.Text = string.Empty;
                passwordText.Text = string.Empty;
                usernameText.Focus();
            }
            con.Close();

        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            usernameText.Text = string.Empty;
            passwordText.Text = string.Empty;
            usernameText.Focus();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                passwordText.PasswordChar = '\0';
            }
            else
            {
                passwordText.PasswordChar = '•';
            }
        }
    }
}
