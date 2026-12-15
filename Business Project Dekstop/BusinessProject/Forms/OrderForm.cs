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
    public partial class OrderForm : Form
    {
        private readonly OrderService _orderService;
        private readonly ProductService _productService;
        public OrderForm()
        {
            InitializeComponent();
            _orderService = new OrderService();
            _productService = new ProductService();
        }
        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadOrdersGrid(_orderService.GetAll());
            LoadNextOrderId();
            txtOrderId.ReadOnly = true;
            txtTotalPrice.ReadOnly = true;
        }
        private void LoadOrdersGrid(List<OrderModel> orders)
        {
            dgvOrders.Rows.Clear();
            foreach (var item in orders)
            {
                dgvOrders.Rows.Add(
                    item.OrderId,
                    item.ProductId,
                    item.CustomerId,
                    item.Quantity,
                    item.TotalPrice
                );
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadOrdersGrid(_orderService.GetAll());
                return;
            }
            if (int.TryParse(txtSearch.Text.Trim(), out int searchId))
            {
                bool exists = _orderService.Find(searchId.ToString());
                if (exists)
                {
                    var matchedOrders = _orderService.GetAll().Where(o => o.OrderId == searchId.ToString()).ToList();
                    LoadOrdersGrid(matchedOrders);
                }
                else
                {
                    dgvOrders.Rows.Clear();
                    MessageBox.Show("Order not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric Order ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void LoadNextOrderId()
        {
            txtOrderId.Text = _orderService.GenerateNextOrderId();
        }
        private void txtProductId_TextChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            string productId = txtProductId.Text.Trim();
            string qtyText = txtQuantity.Text.Trim();

            if (!string.IsNullOrEmpty(productId) && int.TryParse(qtyText, out int quantity) && quantity > 0)
            {
                decimal unitPrice = _productService.GetProductPrice(productId);
                if (unitPrice > 0)
                {
                    decimal totalPrice = unitPrice * quantity;
                    txtTotalPrice.Text = totalPrice.ToString("0.00");
                }
                else
                {
                    txtTotalPrice.Text = "0.00"; // Product ID not found
                }
            }
            else
            {
                txtTotalPrice.Text = string.Empty;
            }
        }
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            string orderId = txtOrderId.Text.Trim();
            string productId = txtProductId.Text.Trim();
            string customerId = txtCustomerId.Text.Trim();
            if (string.IsNullOrEmpty(productId) || string.IsNullOrEmpty(customerId) || !int.TryParse(txtQuantity.Text.Trim(), out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter valid Product ID, Customer ID, and Quantity.","Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtTotalPrice.Text, out decimal totalPrice) || totalPrice <= 0)
            {
                MessageBox.Show("Invalid Product ID or price is zero.", "Product Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show($"Order {orderId} placed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtProductId.Clear();
            txtCustomerId.Clear();
            txtQuantity.Clear();
            txtTotalPrice.Clear();
            LoadNextOrderId();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
