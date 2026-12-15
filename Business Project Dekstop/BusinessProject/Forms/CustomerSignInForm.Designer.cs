namespace BusinessProject.Forms
{
    partial class CustomerSignInForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtCustomerName = new TextBox();
            txtPassword = new TextBox();
            btnClear = new Button();
            btnBack = new Button();
            btnSignIn = new Button();
            label5 = new Label();
            txtCustomerId = new TextBox();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(113, 24);
            label1.Name = "label1";
            label1.Size = new Size(256, 38);
            label1.TabIndex = 0;
            label1.Text = "CREATE ACCOUNT";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.RoyalBlue;
            label2.Location = new Point(88, 72);
            label2.Name = "label2";
            label2.Size = new Size(299, 30);
            label2.TabIndex = 1;
            label2.Text = "Register as a new Customer";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(9, 191);
            label3.Name = "label3";
            label3.Size = new Size(210, 25);
            label3.TabIndex = 2;
            label3.Text = "Enter Customer Name : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(9, 265);
            label4.Name = "label4";
            label4.Size = new Size(148, 25);
            label4.TabIndex = 3;
            label4.Text = "Enter Password :";
            // 
            // txtCustomerName
            // 
            txtCustomerName.BackColor = SystemColors.MenuBar;
            txtCustomerName.Location = new Point(72, 231);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(245, 31);
            txtCustomerName.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = SystemColors.MenuBar;
            txtPassword.Location = new Point(72, 293);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(245, 31);
            txtPassword.TabIndex = 5;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.AliceBlue;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(21, 379);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.AliceBlue;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(362, 379);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = Color.LightSkyBlue;
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSignIn.ForeColor = SystemColors.ActiveCaptionText;
            btnSignIn.Location = new Point(337, 339);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(137, 34);
            btnSignIn.TabIndex = 8;
            btnSignIn.Text = "Sign In";
            btnSignIn.UseVisualStyleBackColor = false;
            btnSignIn.Click += btnSignIn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkBlue;
            label5.Location = new Point(9, 129);
            label5.Name = "label5";
            label5.Size = new Size(177, 25);
            label5.TabIndex = 9;
            label5.Text = "Enter Customer Id : ";
            // 
            // txtCustomerId
            // 
            txtCustomerId.BackColor = SystemColors.MenuBar;
            txtCustomerId.Location = new Point(72, 157);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(245, 31);
            txtCustomerId.TabIndex = 10;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtCustomerId);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnSignIn);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtCustomerName);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(195, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(496, 426);
            panel1.TabIndex = 11;
            // 
            // CustomerSignInForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CustomerSignInForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Registration";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCustomerName;
        private TextBox txtPassword;
        private Button btnClear;
        private Button btnBack;
        private Button btnSignIn;
        private Label label5;
        private TextBox txtCustomerId;
        private Panel panel1;
    }
}