namespace BusinessProject.Forms
{
    partial class UserForm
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
            dgvUsers = new DataGridView();
            lbluser = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnView = new Button();
            btnBack = new Button();
            btnAdd = new Button();
            lblUserDetail = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtRole = new TextBox();
            lblUsername = new Label();
            lblPassword = new Label();
            lblRole = new Label();
            UserName = new DataGridViewTextBoxColumn();
            Password = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // dgvUsers
            // 
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { UserName, Password, Role });
            dgvUsers.Location = new Point(34, 172);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowHeadersWidth = 62;
            dgvUsers.Size = new Size(453, 275);
            dgvUsers.TabIndex = 0;
            // 
            // lbluser
            // 
            lbluser.AutoSize = true;
            lbluser.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbluser.Location = new Point(173, 36);
            lbluser.Name = "lbluser";
            lbluser.Size = new Size(158, 36);
            lbluser.TabIndex = 1;
            lbluser.Text = "User Details";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(34, 125);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(69, 25);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(111, 122);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(220, 31);
            txtSearch.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(366, 120);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(366, 80);
            btnView.Name = "btnView";
            btnView.Size = new Size(112, 34);
            btnView.TabIndex = 5;
            btnView.Text = "View All";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(34, 470);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(647, 470);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblUserDetail
            // 
            lblUserDetail.AutoSize = true;
            lblUserDetail.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblUserDetail.Location = new Point(549, 120);
            lblUserDetail.Name = "lblUserDetail";
            lblUserDetail.Size = new Size(199, 25);
            lblUserDetail.TabIndex = 8;
            lblUserDetail.Text = "Enter User Credentials";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(582, 219);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(177, 31);
            txtUsername.TabIndex = 9;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(582, 320);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(177, 31);
            txtPassword.TabIndex = 10;
            // 
            // txtRole
            // 
            txtRole.Location = new Point(582, 416);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(177, 31);
            txtRole.TabIndex = 11;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(512, 172);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(140, 25);
            lblUsername.TabIndex = 12;
            lblUsername.Text = "Enter Username:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(512, 273);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(136, 25);
            lblPassword.TabIndex = 13;
            lblPassword.Text = "Enter Password:";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(512, 376);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(95, 25);
            lblRole.TabIndex = 14;
            lblRole.Text = "Enter Role:";
            // 
            // UserName
            // 
            UserName.DataPropertyName = "UserName";
            UserName.HeaderText = "UserName";
            UserName.MinimumWidth = 8;
            UserName.Name = "UserName";
            UserName.Width = 150;
            // 
            // Password
            // 
            Password.DataPropertyName = "Password";
            Password.HeaderText = "Password";
            Password.MinimumWidth = 8;
            Password.Name = "Password";
            Password.Width = 150;
            // 
            // Role
            // 
            Role.DataPropertyName = "Role";
            Role.HeaderText = "Role";
            Role.MinimumWidth = 8;
            Role.Name = "Role";
            Role.Width = 150;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(781, 535);
            Controls.Add(lblRole);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(txtRole);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUserDetail);
            Controls.Add(btnAdd);
            Controls.Add(btnBack);
            Controls.Add(btnView);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lbluser);
            Controls.Add(dgvUsers);
            Name = "UserForm";
            Text = "User";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvUsers;
        private Label lbluser;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnView;
        private DataGridViewTextBoxColumn UserName;
        private DataGridViewTextBoxColumn Password;
        private DataGridViewTextBoxColumn Role;
        private Button btnBack;
        private Button btnAdd;
        private Label lblUserDetail;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtRole;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblRole;
    }
}