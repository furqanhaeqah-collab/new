using BusinessProject.Service;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BusinessProject.Forms
{
    public partial class LoginForm : Form
    {
        private UserService userService;
        public LoginForm()
        {
            InitializeComponent();
            userService = new UserService();
            PasswordTextBox.UseSystemPasswordChar = true;
            this.AcceptButton = loginbutton;
            this.CancelButton = ExitButton;
        }
        private void UsernameTextBox_TextChanged(object sender, EventArgs e)
        {
        }
        private void PasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            PasswordTextBox.UseSystemPasswordChar = !ShowPasswordCheckBox.Checked;
        }
        private void loginbutton_Click(object sender, EventArgs e)
        {
            string UserName = UsernameTextBox.Text.Trim();
            string Password = PasswordTextBox.Text;
            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Please enter both username and password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string Role = userService.CheckCredentials(UserName, Password);
                if (Role != null)
                {
                    MessageBox.Show("Login Successful! Welcome.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (Role == "Admin")
                    {
                        AdminDashboardForm adminForm = new AdminDashboardForm();
                        adminForm.Show();
                    }
                    else if (Role == "Customer")
                    {
                        CustomerDashboardForm customerForm = new CustomerDashboardForm();
                        customerForm.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        PasswordTextBox.Clear();
                        PasswordTextBox.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ExitButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Application", MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void CustomerLink_Click(object sender, EventArgs e)
        {
            CustomerSignInForm customerForm = new CustomerSignInForm();
            customerForm.ShowDialog(this);
        }
    }
}
