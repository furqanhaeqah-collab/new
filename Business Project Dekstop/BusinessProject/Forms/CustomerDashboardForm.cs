using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BusinessProject.Forms
{
    public partial class CustomerDashboardForm : Form
    {
        public CustomerDashboardForm()
        {
            InitializeComponent();
        }
        private void LoadFormInPanel(Form childForm)
        {
            panel1.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(childForm);
            childForm.Show();
        }
        private void ProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductCustomerForm viewProd = new ProductCustomerForm();
            viewProd.Show();
            LoadFormInPanel(new ProductCustomerForm());
        }
        private void OrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrderForm Order = new OrderForm();
            Order.Show();
            LoadFormInPanel(new OrderForm());
        }
        private void FeedbackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FeedbackForm Fb = new FeedbackForm();
            Fb.Show();
            LoadFormInPanel(new FeedbackForm());
        }
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }
    }
}
