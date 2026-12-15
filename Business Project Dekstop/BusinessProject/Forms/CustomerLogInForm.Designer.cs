namespace BusinessProject.Forms
{
    partial class CustomerLogInForm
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
            LoginPanel = new Panel();
            loginbutton = new Button();
            ExitButton = new Button();
            ShowPasswordCheckBox = new CheckBox();
            PasswordLabel = new Label();
            txtPassword = new TextBox();
            txtCustomerId = new TextBox();
            UsernameLabel = new Label();
            Welcome = new Label();
            Title = new Label();
            LoginPanel.SuspendLayout();
            SuspendLayout();
            // 
            // LoginPanel
            // 
            LoginPanel.BackColor = Color.White;
            LoginPanel.BorderStyle = BorderStyle.FixedSingle;
            LoginPanel.Controls.Add(loginbutton);
            LoginPanel.Controls.Add(ExitButton);
            LoginPanel.Controls.Add(ShowPasswordCheckBox);
            LoginPanel.Controls.Add(PasswordLabel);
            LoginPanel.Controls.Add(txtPassword);
            LoginPanel.Controls.Add(txtCustomerId);
            LoginPanel.Controls.Add(UsernameLabel);
            LoginPanel.Controls.Add(Welcome);
            LoginPanel.Controls.Add(Title);
            LoginPanel.Location = new Point(125, 5);
            LoginPanel.Name = "LoginPanel";
            LoginPanel.Size = new Size(472, 440);
            LoginPanel.TabIndex = 1;
            // 
            // loginbutton
            // 
            loginbutton.BackColor = Color.SkyBlue;
            loginbutton.FlatStyle = FlatStyle.Flat;
            loginbutton.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginbutton.ForeColor = Color.White;
            loginbutton.Location = new Point(40, 350);
            loginbutton.Name = "loginbutton";
            loginbutton.Size = new Size(210, 45);
            loginbutton.TabIndex = 8;
            loginbutton.Text = "LOGIN";
            loginbutton.UseVisualStyleBackColor = false;
            loginbutton.Click += btnLogIn_Click;
            // 
            // ExitButton
            // 
            ExitButton.BackColor = Color.FromArgb(23, 43, 77);
            ExitButton.FlatStyle = FlatStyle.Flat;
            ExitButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ExitButton.ForeColor = Color.White;
            ExitButton.Location = new Point(278, 350);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(115, 45);
            ExitButton.TabIndex = 7;
            ExitButton.Text = "EXIT";
            ExitButton.UseVisualStyleBackColor = false;
            ExitButton.Click += ExitButton_Click;
            // 
            // ShowPasswordCheckBox
            // 
            ShowPasswordCheckBox.AutoSize = true;
            ShowPasswordCheckBox.Location = new Point(40, 305);
            ShowPasswordCheckBox.Name = "ShowPasswordCheckBox";
            ShowPasswordCheckBox.Size = new Size(162, 29);
            ShowPasswordCheckBox.TabIndex = 6;
            ShowPasswordCheckBox.Text = "Show Password";
            ShowPasswordCheckBox.UseVisualStyleBackColor = true;
            ShowPasswordCheckBox.Click += PasswordCheckBox_CheckedChanged;
            // 
            // PasswordLabel
            // 
            PasswordLabel.AutoSize = true;
            PasswordLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PasswordLabel.Location = new Point(40, 230);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(112, 28);
            PasswordLabel.TabIndex = 5;
            PasswordLabel.Text = "Password :";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(40, 255);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(340, 37);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtCustomerId
            // 
            txtCustomerId.Font = new Font("Segoe UI", 11F);
            txtCustomerId.Location = new Point(40, 175);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(340, 37);
            txtCustomerId.TabIndex = 3;
            // 
            // UsernameLabel
            // 
            UsernameLabel.AutoSize = true;
            UsernameLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UsernameLabel.Location = new Point(40, 150);
            UsernameLabel.Name = "UsernameLabel";
            UsernameLabel.Size = new Size(137, 28);
            UsernameLabel.TabIndex = 2;
            UsernameLabel.Text = "Customer Id :";
            // 
            // Welcome
            // 
            Welcome.AutoSize = true;
            Welcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Welcome.ForeColor = Color.SteelBlue;
            Welcome.Location = new Point(40, 89);
            Welcome.Name = "Welcome";
            Welcome.Size = new Size(365, 32);
            Welcome.TabIndex = 1;
            Welcome.Text = "Welcome Back, Dear Customer";
            Welcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Title
            // 
            Title.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Title.ForeColor = Color.Navy;
            Title.Location = new Point(-28, 36);
            Title.Name = "Title";
            Title.Size = new Size(522, 40);
            Title.TabIndex = 0;
            Title.Text = "SHOP MANAGEMENT SYSTEM";
            Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CustomerLogInForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LoginPanel);
            Name = "CustomerLogInForm";
            Text = "CustomerLogInForm";
            LoginPanel.ResumeLayout(false);
            LoginPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel LoginPanel;
        private Button loginbutton;
        private Button ExitButton;
        private CheckBox ShowPasswordCheckBox;
        private Label PasswordLabel;
        private TextBox txtPassword;
        private TextBox txtCustomerId;
        private Label UsernameLabel;
        private Label Welcome;
        private Label Title;
    }
}