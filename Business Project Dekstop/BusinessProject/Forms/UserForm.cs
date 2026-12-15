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
    public partial class UserForm : Form
    {
        private readonly UserService _userService;
        public UserForm()
        {
            InitializeComponent();
            _userService = new UserService();
        }
        private void UserForm_Load(object sender, EventArgs e)
        {
            ConfigureGridColumns();
            LoadAllUsers();
        }

        private void ConfigureGridColumns()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.Columns.Clear();
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "UserName", HeaderText = "UserName", DataPropertyName = "Username" });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Password", HeaderText = "Password", DataPropertyName = "Password" });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Role", HeaderText = "Role", DataPropertyName = "Role" });
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("Please enter a Username or Role to search.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllUsers();
                return;
            }
            try
            {
                List<UserModel> allUsers = _userService.GetAll();
                var filtered = allUsers
                    .Where(u => (!string.IsNullOrEmpty(u.UserName) && u.UserName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                (!string.IsNullOrEmpty(u.Role) && u.Role.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
                if (filtered.Count == 0)
                {
                    MessageBox.Show("No matching user found.", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnView_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAllUsers();
        }
        private void LoadAllUsers()
        {
            try
            {
                List<UserModel> users = _userService.GetAll();
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            UserModel user = new UserModel
            {
                UserName = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                Role = txtRole.Text.Trim()
            };
            try
            {
               _userService.Add(user);
                MessageBox.Show("User added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllUsers();
                txtUsername.Clear();
                txtPassword.Clear();
                txtRole.Clear();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Failed to add user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
