using BusinessProject.Model;
using BusinessProject.Repo;
using BusinessProject.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BusinessProject.Forms
{
    public partial class FeedbackForm : Form
    {
        private readonly FeedbackService _feedbackService;
        public FeedbackForm()
        {
            InitializeComponent();
            _feedbackService = new FeedbackService();
        }
        private void FeedbackForm_Load(object sender, EventArgs e)
        {
            LoadFeedbackGrid(_feedbackService.GetAll());
        }
        private void LoadFeedbackGrid(List<FeedbackModel> feedbacks)
        {
            dgvFeedback.Rows.Clear();

            foreach (var item in feedbacks)
            {
                dgvFeedback.Rows.Add(item.name, item.feedback, item.rating);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtFeedback.Text) ||
                !int.TryParse(txtRating.Text.Trim(), out int rating))
            {
                MessageBox.Show("Please enter Name, Feedback, and a numeric Rating (e.g., 1-5).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (rating < 1 || rating > 5)
            {
                MessageBox.Show("Rating should be between 1-5.", "Invalid Rating", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                FeedbackModel fb = new FeedbackModel
                {
                    name = txtName.Text.Trim(),
                    feedback = txtFeedback.Text.Trim(),
                    rating = rating
                };
                if (_feedbackService.Add(fb))
                {
                    MessageBox.Show("Feedback successfully added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadFeedbackGrid(_feedbackService.GetAll());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchName = txtName.Text.Trim();
            if (string.IsNullOrEmpty(searchName))
            {
                LoadFeedbackGrid(_feedbackService.GetAll());
                return;
            }
            var exists = _feedbackService.Find(searchName);
            if (exists)
            {
                var matchedFeedbacks = _feedbackService.GetAll().Where(f => f.name.Equals(searchName, StringComparison.OrdinalIgnoreCase)).ToList();
                LoadFeedbackGrid(matchedFeedbacks);
            }
            else
            {
                dgvFeedback.Rows.Clear();
                MessageBox.Show("No such feedback found of this name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Enter Name to delete", "Missing Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirm = MessageBox.Show($"Do we need to delete feedback of '{name}' ?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    if (_feedbackService.Delete(name))
                    {
                        MessageBox.Show("Feedack Deleted Succesfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadFeedbackGrid(_feedbackService.GetAll());
                    }
                    else
                    {
                        MessageBox.Show("No such feedback found of this name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ClearFields()
        {
            txtName.Clear();
            txtFeedback.Clear();
            txtRating.Clear();
        }
        private void dgvFeedback_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvFeedback.Rows[e.RowIndex].Cells[0].Value != null)
            {
                txtName.Text = dgvFeedback.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtFeedback.Text = dgvFeedback.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtRating.Text = dgvFeedback.Rows[e.RowIndex].Cells[2].Value.ToString();
            }
        }
    }
}
