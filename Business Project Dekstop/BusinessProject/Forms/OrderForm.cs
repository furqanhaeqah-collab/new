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
        public OrderForm()
        {
            InitializeComponent();
            _orderService = new OrderService();
        }
        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadOrdersGrid(_orderService.GetAll());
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
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtOrderId.Text.Trim(), out int orderId) ||
                    !int.TryParse(txtProductId.Text.Trim(), out int productId) ||
                    !int.TryParse(txtCustomerId.Text.Trim(), out int customerId) ||
                    !int.TryParse(txtQuantity.Text.Trim(), out int quantity) ||
                    !float.TryParse(txtTotalPrice.Text.Trim(), out float totalPrice))
                {
                    MessageBox.Show("Enter Valid values.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                OrderModel newOrder = new OrderModel
                {
                    OrderId = orderId.ToString(),
                    ProductId = productId.ToString(),
                    CustomerId = customerId.ToString(),
                    Quantity = quantity,
                    TotalPrice = totalPrice
                };
                bool isPlaced = _orderService.Add(newOrder);

                if (isPlaced)
                {
                    MessageBox.Show("Order successfully placed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadOrdersGrid(_orderService.GetAll());
                }
                else
                {
                    MessageBox.Show("Order cannot be placed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ClearInputs()
        {
            txtOrderId.Clear();
            txtProductId.Clear();
            txtCustomerId.Clear();
            txtQuantity.Clear();
            txtTotalPrice.Clear();
        }
        private void OrderForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
