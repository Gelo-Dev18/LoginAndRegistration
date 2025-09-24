using Microsoft.Data.SqlClient;
//using System.Data.SqlClient;
using BCrypt.Net; //used for hashing password
namespace LoginAndRegistration

{
    public partial class formRegister : Form
    {
        public formRegister()
        {
            InitializeComponent();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        public void EmptyTextBox()
        {
            usernameText.Text = string.Empty;
            passwordText.Text = string.Empty;
            confirmPasswordText.Text = string.Empty;
        }

        SqlConnection con = new SqlConnection("Data Source=GELO-THE-POGI\\SQLEXPRESS;Initial Catalog=LoginRegister;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"); // Establish a connection
        SqlCommand cmd = new SqlCommand(); //Represent SQL query to execute commane like SELECT or CRUD operation
        SqlDataAdapter dataAdapter = new SqlDataAdapter(); // Act like a bridge, FETCH data from the database!

        private void registerButton_Click(object sender, EventArgs e)
        {
            // Checks if username exist!
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM userTable WHERE username=@username", con);
            cmd.Parameters.AddWithValue("@username", usernameText.Text);
            con.Open();
            var result = cmd.ExecuteScalar();
            con.Close();

            if (result != null)
            {
                MessageBox.Show(string.Format("Username {0} already exist", usernameText.Text));
                return;
            }
            //check if textbox is empty
            if (usernameText.Text == "" && passwordText.Text == "" && confirmPasswordText.Text == "")
            {
                MessageBox.Show("Please fill up the blank.", "Failed to Register!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (passwordText.Text == confirmPasswordText.Text)
            {
                con.Open(); //always use open before executing SQL commands like CRUD operation

                //string queryRegister = "INSERT INTO userTable VALUES('" + usernameText.Text + "', '" + passwordText.Text + "')";
                //cmd = new SqlCommand(queryRegister, con);
                //cmd.ExecuteNonQuery(); // use to run sql command or execute sql command but don't return data. GOOD for registeration or updating!

                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(passwordText.Text, 12); //to hash password // Number 12 indicates how many iteration so to harder to guess by the ATTACKERS!

                string queryRegister = "INSERT INTO userTable VALUES(@username, @password)"; 
                cmd = new SqlCommand(queryRegister, con);
                cmd.Parameters.AddWithValue("@username", usernameText.Text);
                cmd.Parameters.AddWithValue("@password", hashedPassword);
                cmd.ExecuteNonQuery();

                con.Close(); //after completing after an SQL command or when done

                EmptyTextBox();
                usernameText.Focus();
                MessageBox.Show("Your Account Created Successfully", "Registration Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            { 
                //usernameText.Text = string.Empty;
                passwordText.Text = ""; //Empty string after showing Messagebox
                confirmPasswordText.Text = "";
                passwordText.Focus();// mapupunta ulit sa passwordText after lumabas ng messageBox
                MessageBox.Show("Password does not match!", "Make sure you password is match!", MessageBoxButtons.OK, MessageBoxIcon.Warning);         
            }


            
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            // Clear all text box
            usernameText.Text = string.Empty;
            passwordText.Text = string.Empty;
            confirmPasswordText.Text = string.Empty;
            usernameText.Focus();

        }

        private void showPasswordBtn_CheckedChanged(object sender, EventArgs e)
        {
            if (showPasswordBtn.Checked)
            {
                passwordText.PasswordChar = '\0';
                confirmPasswordText.PasswordChar = '\0';
            }
            else
            {
                passwordText.PasswordChar = '•';
                confirmPasswordText.PasswordChar = '•';
            }
        }

        private void backToLoginBtn_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();// hides the form
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
