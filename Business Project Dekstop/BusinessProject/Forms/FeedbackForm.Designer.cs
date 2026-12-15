namespace BusinessProject.Forms
{
    partial class FeedbackForm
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
            txtRating = new TextBox();
            txtName = new TextBox();
            txtFeedback = new TextBox();
            dgvFeedback = new DataGridView();
            name = new DataGridViewTextBoxColumn();
            feedback = new DataGridViewTextBoxColumn();
            rating = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnBack = new Button();
            btnSearch = new Button();
            label6 = new Label();
            txtSearchName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvFeedback).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(289, 9);
            label1.Name = "label1";
            label1.Size = new Size(278, 32);
            label1.TabIndex = 0;
            label1.Text = "Feedback Management";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(508, 116);
            label2.Name = "label2";
            label2.Size = new Size(116, 25);
            label2.TabIndex = 1;
            label2.Text = "Enter Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(508, 178);
            label3.Name = "label3";
            label3.Size = new Size(144, 25);
            label3.TabIndex = 2;
            label3.Text = "Enter Feedback:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(508, 240);
            label4.Name = "label4";
            label4.Size = new Size(124, 25);
            label4.TabIndex = 3;
            label4.Text = "Enter Rating:";
            // 
            // txtRating
            // 
            txtRating.Location = new Point(537, 268);
            txtRating.Name = "txtRating";
            txtRating.Size = new Size(230, 31);
            txtRating.TabIndex = 5;
            // 
            // txtName
            // 
            txtName.Location = new Point(544, 144);
            txtName.Name = "txtName";
            txtName.Size = new Size(223, 31);
            txtName.TabIndex = 6;
            // 
            // txtFeedback
            // 
            txtFeedback.Location = new Point(537, 206);
            txtFeedback.Name = "txtFeedback";
            txtFeedback.Size = new Size(230, 31);
            txtFeedback.TabIndex = 7;
            // 
            // dgvFeedback
            // 
            dgvFeedback.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFeedback.Columns.AddRange(new DataGridViewColumn[] { name, feedback, rating });
            dgvFeedback.Location = new Point(27, 101);
            dgvFeedback.Name = "dgvFeedback";
            dgvFeedback.RowHeadersVisible = false;
            dgvFeedback.RowHeadersWidth = 62;
            dgvFeedback.Size = new Size(451, 225);
            dgvFeedback.TabIndex = 8;
            // 
            // name
            // 
            name.HeaderText = "Name";
            name.MinimumWidth = 8;
            name.Name = "name";
            name.Width = 150;
            // 
            // feedback
            // 
            feedback.HeaderText = "Feedback";
            feedback.MinimumWidth = 8;
            feedback.Name = "feedback";
            feedback.Width = 150;
            // 
            // rating
            // 
            rating.HeaderText = "Rating";
            rating.MinimumWidth = 8;
            rating.Name = "rating";
            rating.Width = 150;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(655, 340);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(655, 393);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(38, 353);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(38, 393);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 13;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(366, 62);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 67);
            label6.Name = "label6";
            label6.Size = new Size(108, 25);
            label6.TabIndex = 15;
            label6.Text = "Enter Name:";
            // 
            // txtSearchName
            // 
            txtSearchName.Location = new Point(141, 64);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(150, 31);
            txtSearchName.TabIndex = 16;
            // 
            // FeedbackForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtSearchName);
            Controls.Add(label6);
            Controls.Add(btnSearch);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(dgvFeedback);
            Controls.Add(txtFeedback);
            Controls.Add(txtName);
            Controls.Add(txtRating);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FeedbackForm";
            Text = "Feedback";
            ((System.ComponentModel.ISupportInitialize)dgvFeedback).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtRating;
        private TextBox txtName;
        private TextBox txtFeedback;
        private DataGridView dgvFeedback;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnClear;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn feedback;
        private DataGridViewTextBoxColumn rating;
        private Button btnBack;
        private Button btnSearch;
        private Label label6;
        private TextBox txtSearchName;
    }
}