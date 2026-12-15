using BusinessProject.Model;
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
    public partial class CustomerSignInForm : Form
    {
        private readonly CustomerService _customerService;
        public CustomerSignInForm()
        {
            InitializeComponent();
            _customerService = new CustomerService();
        }
        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string CustomerId = txtCustomerId.Text.Trim();
            string CustomerName = txtCustomerName.Text.Trim();
            string Password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(CustomerId) || string.IsNullOrEmpty(CustomerName) || string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                CustomerModel Customer = new CustomerModel
                {
                    CustomerId = CustomerId,
                    CustomerName = CustomerName,
                    Password = Password
                };
                bool isSaved = _customerService.Add(Customer);
                MessageBox.Show("Customer account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating account: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPassword.Clear();
            txtCustomerName.Focus();
            txtCustomerId.Focus();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}
