namespace BusinessProject.Forms
{
    partial class LoginForm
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
            CustomerLogInLink = new LinkLabel();
            CustomerSignInLink = new LinkLabel();
            loginbutton = new Button();
            ExitButton = new Button();
            ShowPasswordCheckBox = new CheckBox();
            PasswordLabel = new Label();
            PasswordTextBox = new TextBox();
            UsernameTextBox = new TextBox();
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
            LoginPanel.Controls.Add(CustomerLogInLink);
            LoginPanel.Controls.Add(CustomerSignInLink);
            LoginPanel.Controls.Add(loginbutton);
            LoginPanel.Controls.Add(ExitButton);
            LoginPanel.Controls.Add(ShowPasswordCheckBox);
            LoginPanel.Controls.Add(PasswordLabel);
            LoginPanel.Controls.Add(PasswordTextBox);
            LoginPanel.Controls.Add(UsernameTextBox);
            LoginPanel.Controls.Add(UsernameLabel);
            LoginPanel.Controls.Add(Welcome);
            LoginPanel.Controls.Add(Title);
            LoginPanel.Location = new Point(194, 40);
            LoginPanel.Name = "LoginPanel";
            LoginPanel.Size = new Size(550, 440);
            LoginPanel.TabIndex = 0;
            // 
            // CustomerLogInLink
            // 
            CustomerLogInLink.AutoSize = true;
            CustomerLogInLink.LinkColor = Color.Navy;
            CustomerLogInLink.Location = new Point(379, 309);
            CustomerLogInLink.Name = "CustomerLogInLink";
            CustomerLogInLink.Size = new Size(170, 25);
            CustomerLogInLink.TabIndex = 10;
            CustomerLogInLink.TabStop = true;
            CustomerLogInLink.Text = "/ Customer Login In";
            CustomerLogInLink.Click += CustomerLogInLink_Click;
            // 
            // CustomerSignInLink
            // 
            CustomerSignInLink.AutoSize = true;
            CustomerSignInLink.LinkColor = Color.Navy;
            CustomerSignInLink.Location = new Point(231, 309);
            CustomerSignInLink.Name = "CustomerSignInLink";
            CustomerSignInLink.Size = new Size(149, 25);
            CustomerSignInLink.TabIndex = 9;
            CustomerSignInLink.TabStop = true;
            CustomerSignInLink.Text = "Customer Sign In";
            CustomerSignInLink.Click += CustomerSigninLink_Click;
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
            loginbutton.Click += loginbutton_Click;
            // 
            // ExitButton
            // 
            ExitButton.BackColor = Color.FromArgb(23, 43, 77);
            ExitButton.FlatStyle = FlatStyle.Flat;
            ExitButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ExitButton.ForeColor = Color.White;
            ExitButton.Location = new Point(387, 350);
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
            // PasswordTextBox
            // 
            PasswordTextBox.Font = new Font("Segoe UI", 11F);
            PasswordTextBox.Location = new Point(40, 255);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(340, 37);
            PasswordTextBox.TabIndex = 4;
            PasswordTextBox.UseSystemPasswordChar = true;
            // 
            // UsernameTextBox
            // 
            UsernameTextBox.Font = new Font("Segoe UI", 11F);
            UsernameTextBox.Location = new Point(40, 175);
            UsernameTextBox.Name = "UsernameTextBox";
            UsernameTextBox.Size = new Size(340, 37);
            UsernameTextBox.TabIndex = 3;
            // 
            // UsernameLabel
            // 
            UsernameLabel.AutoSize = true;
            UsernameLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UsernameLabel.Location = new Point(40, 150);
            UsernameLabel.Name = "UsernameLabel";
            UsernameLabel.Size = new Size(117, 28);
            UsernameLabel.TabIndex = 2;
            UsernameLabel.Text = "Username :";
            // 
            // Welcome
            // 
            Welcome.AutoSize = true;
            Welcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Welcome.ForeColor = Color.SteelBlue;
            Welcome.Location = new Point(179, 88);
            Welcome.Name = "Welcome";
            Welcome.Size = new Size(179, 32);
            Welcome.TabIndex = 1;
            Welcome.Text = "Welcome Back";
            Welcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Title
            // 
            Title.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Title.ForeColor = Color.Navy;
            Title.Location = new Point(13, 36);
            Title.Name = "Title";
            Title.Size = new Size(522, 40);
            Title.TabIndex = 0;
            Title.Text = "SHOP MANAGEMENT SYSTEM";
            Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(878, 503);
            Controls.Add(LoginPanel);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Shop Management System – Login";
            LoginPanel.ResumeLayout(false);
            LoginPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel LoginPanel;
        private Label Title;
        private Label Welcome;
        private TextBox UsernameTextBox;
        private Label UsernameLabel;
        private Label PasswordLabel;
        private TextBox PasswordTextBox;
        private Button loginbutton;
        private Button ExitButton;
        private CheckBox ShowPasswordCheckBox;
        private LinkLabel CustomerSignInLink;
        private LinkLabel CustomerLogInLink;
    }
}