namespace LoginAndRegistration
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            registerButton = new Button();
            label5 = new Label();
            clearBtn = new Button();
            checkBox1 = new CheckBox();
            label3 = new Label();
            label2 = new Label();
            passwordText = new TextBox();
            usernameText = new TextBox();
            label1 = new Label();
            gotoRegisterBtn = new Label();
            closeBtn = new Button();
            SuspendLayout();
            // 
            // registerButton
            // 
            registerButton.BackColor = Color.LightSteelBlue;
            registerButton.FlatAppearance.BorderSize = 0;
            registerButton.Font = new Font("Trebuchet MS", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            registerButton.ForeColor = SystemColors.ButtonFace;
            registerButton.Location = new Point(146, 404);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(234, 52);
            registerButton.TabIndex = 26;
            registerButton.Text = "Login";
            registerButton.UseVisualStyleBackColor = false;
            registerButton.Click += registerButton_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(101, 576);
            label5.Name = "label5";
            label5.Size = new Size(318, 23);
            label5.TabIndex = 23;
            label5.Text = "If you have no account please Register";
            // 
            // clearBtn
            // 
            clearBtn.BackColor = Color.LightSteelBlue;
            clearBtn.FlatAppearance.BorderSize = 0;
            clearBtn.Font = new Font("Trebuchet MS", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clearBtn.ForeColor = SystemColors.ButtonFace;
            clearBtn.Location = new Point(146, 472);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(234, 52);
            clearBtn.TabIndex = 22;
            clearBtn.Text = "Clear";
            clearBtn.UseVisualStyleBackColor = false;
            clearBtn.Click += clearBtn_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox1.ForeColor = SystemColors.ButtonFace;
            checkBox1.Location = new Point(302, 343);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(136, 24);
            checkBox1.TabIndex = 21;
            checkBox1.Text = "Show Password";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(68, 274);
            label3.Name = "label3";
            label3.Size = new Size(83, 23);
            label3.TabIndex = 19;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(68, 191);
            label2.Name = "label2";
            label2.Size = new Size(90, 23);
            label2.TabIndex = 18;
            label2.Text = "Username";
            // 
            // passwordText
            // 
            passwordText.Location = new Point(68, 300);
            passwordText.Name = "passwordText";
            passwordText.PasswordChar = '•';
            passwordText.Size = new Size(370, 27);
            passwordText.TabIndex = 17;
            // 
            // usernameText
            // 
            usernameText.Location = new Point(68, 217);
            usernameText.Name = "usernameText";
            usernameText.Size = new Size(370, 27);
            usernameText.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(146, 118);
            label1.Name = "label1";
            label1.Size = new Size(238, 43);
            label1.TabIndex = 14;
            label1.Text = "Login System!";
            // 
            // gotoRegisterBtn
            // 
            gotoRegisterBtn.AutoSize = true;
            gotoRegisterBtn.Cursor = Cursors.Hand;
            gotoRegisterBtn.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gotoRegisterBtn.ForeColor = SystemColors.ButtonFace;
            gotoRegisterBtn.Location = new Point(210, 608);
            gotoRegisterBtn.Name = "gotoRegisterBtn";
            gotoRegisterBtn.Size = new Size(118, 20);
            gotoRegisterBtn.TabIndex = 27;
            gotoRegisterBtn.Text = "Create Account";
            gotoRegisterBtn.Click += gotoRegisterBtn_Click;
            // 
            // closeBtn
            // 
            closeBtn.BackColor = Color.Red;
            closeBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            closeBtn.Location = new Point(456, 12);
            closeBtn.Name = "closeBtn";
            closeBtn.Size = new Size(36, 32);
            closeBtn.TabIndex = 28;
            closeBtn.Text = "X";
            closeBtn.UseVisualStyleBackColor = false;
            closeBtn.Click += closeBtn_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(504, 718);
            Controls.Add(closeBtn);
            Controls.Add(gotoRegisterBtn);
            Controls.Add(registerButton);
            Controls.Add(label5);
            Controls.Add(clearBtn);
            Controls.Add(checkBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(passwordText);
            Controls.Add(usernameText);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button registerButton;
        private Label label5;
        private Button clearBtn;
        private CheckBox checkBox1;
        private Label label3;
        private Label label2;
        private TextBox passwordText;
        private TextBox usernameText;
        private Label label1;
        private Label gotoRegisterBtn;
        private Button closeBtn;
    }
}