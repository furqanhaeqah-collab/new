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
    public partial class CustomerLogInForm : Form
    {
        private readonly CustomerService _customerService;
        public CustomerLogInForm()
        {
            InitializeComponent();
            _customerService = new CustomerService();
        }
        private void btnLogIn_Click(object sender, EventArgs e)
        {
            string customerId = txtCustomerId.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(customerId) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Customer ID and Password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool isValidCustomer = _customerService.Find(customerId, password);
            if (isValidCustomer)
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CustomerDashboardForm customerForm = new CustomerDashboardForm();
                customerForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid Customer ID or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !ShowPasswordCheckBox.Checked;
        }
        private void ExitButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Application", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
