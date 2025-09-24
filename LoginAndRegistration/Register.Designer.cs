namespace LoginAndRegistration
{
    partial class formRegister
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            usernameText = new TextBox();
            confirmPasswordText = new TextBox();
            passwordText = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            showPasswordBtn = new CheckBox();
            clearBtn = new Button();
            label5 = new Label();
            registerButton = new Button();
            backToLoginBtn = new Label();
            closeBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(40, 117);
            label1.Name = "label1";
            label1.Size = new Size(213, 43);
            label1.TabIndex = 0;
            label1.Text = "Get Started!";
            // 
            // usernameText
            // 
            usernameText.Location = new Point(50, 217);
            usernameText.Name = "usernameText";
            usernameText.Size = new Size(370, 27);
            usernameText.TabIndex = 1;
            // 
            // confirmPasswordText
            // 
            confirmPasswordText.Location = new Point(50, 390);
            confirmPasswordText.Name = "confirmPasswordText";
            confirmPasswordText.PasswordChar = '•';
            confirmPasswordText.Size = new Size(370, 27);
            confirmPasswordText.TabIndex = 2;
            // 
            // passwordText
            // 
            passwordText.Location = new Point(50, 300);
            passwordText.Name = "passwordText";
            passwordText.PasswordChar = '•';
            passwordText.Size = new Size(370, 27);
            passwordText.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(50, 191);
            label2.Name = "label2";
            label2.Size = new Size(90, 23);
            label2.TabIndex = 4;
            label2.Text = "Username";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(50, 274);
            label3.Name = "label3";
            label3.Size = new Size(83, 23);
            label3.TabIndex = 5;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(50, 364);
            label4.Name = "label4";
            label4.Size = new Size(151, 23);
            label4.TabIndex = 6;
            label4.Text = "Confirm Password";
            // 
            // showPasswordBtn
            // 
            showPasswordBtn.AutoSize = true;
            showPasswordBtn.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            showPasswordBtn.ForeColor = SystemColors.ButtonFace;
            showPasswordBtn.Location = new Point(284, 433);
            showPasswordBtn.Name = "showPasswordBtn";
            showPasswordBtn.Size = new Size(136, 24);
            showPasswordBtn.TabIndex = 7;
            showPasswordBtn.Text = "Show Password";
            showPasswordBtn.UseVisualStyleBackColor = true;
            showPasswordBtn.CheckedChanged += showPasswordBtn_CheckedChanged;
            // 
            // clearBtn
            // 
            clearBtn.BackColor = Color.LightSteelBlue;
            clearBtn.FlatAppearance.BorderSize = 0;
            clearBtn.Font = new Font("Trebuchet MS", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clearBtn.ForeColor = SystemColors.ButtonFace;
            clearBtn.Location = new Point(128, 548);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(234, 52);
            clearBtn.TabIndex = 9;
            clearBtn.Text = "Clear";
            clearBtn.UseVisualStyleBackColor = false;
            clearBtn.Click += clearBtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(139, 615);
            label5.Name = "label5";
            label5.Size = new Size(215, 23);
            label5.TabIndex = 10;
            label5.Text = "Already have an Account?";
            label5.Click += label5_Click;
            // 
            // registerButton
            // 
            registerButton.BackColor = Color.LightSteelBlue;
            registerButton.FlatAppearance.BorderSize = 0;
            registerButton.Font = new Font("Trebuchet MS", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            registerButton.ForeColor = SystemColors.ButtonFace;
            registerButton.Location = new Point(128, 475);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(234, 52);
            registerButton.TabIndex = 13;
            registerButton.Text = "Register";
            registerButton.UseVisualStyleBackColor = false;
            registerButton.Click += registerButton_Click;
            // 
            // backToLoginBtn
            // 
            backToLoginBtn.AutoSize = true;
            backToLoginBtn.Cursor = Cursors.Hand;
            backToLoginBtn.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backToLoginBtn.ForeColor = SystemColors.ButtonFace;
            backToLoginBtn.Location = new Point(195, 641);
            backToLoginBtn.Name = "backToLoginBtn";
            backToLoginBtn.Size = new Size(103, 20);
            backToLoginBtn.TabIndex = 14;
            backToLoginBtn.Text = "Back to Login";
            backToLoginBtn.Click += backToLoginBtn_Click;
            // 
            // closeBtn
            // 
            closeBtn.BackColor = Color.Red;
            closeBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            closeBtn.Location = new Point(424, 12);
            closeBtn.Name = "closeBtn";
            closeBtn.Size = new Size(36, 32);
            closeBtn.TabIndex = 29;
            closeBtn.Text = "X";
            closeBtn.UseVisualStyleBackColor = false;
            closeBtn.Click += closeBtn_Click;
            // 
            // formRegister
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(472, 715);
            Controls.Add(closeBtn);
            Controls.Add(backToLoginBtn);
            Controls.Add(registerButton);
            Controls.Add(label5);
            Controls.Add(clearBtn);
            Controls.Add(showPasswordBtn);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(passwordText);
            Controls.Add(confirmPasswordText);
            Controls.Add(usernameText);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "formRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox usernameText;
        private TextBox confirmPasswordText;
        private TextBox passwordText;
        private Label label2;
        private Label label3;
        private Label label4;
        private CheckBox showPasswordBtn;
        private Button clearBtn;
        private Label label5;
        private Button registerButton;
        private Label backToLoginBtn;
        private Button closeBtn;
    }
}
