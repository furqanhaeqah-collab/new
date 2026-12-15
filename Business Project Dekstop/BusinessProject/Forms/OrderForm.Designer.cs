namespace BusinessProject.Forms
{
    partial class OrderForm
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
            dgvOrders = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            label3 = new Label();
            txtOrderId = new TextBox();
            txtProductId = new TextBox();
            txtQuantity = new TextBox();
            txtCustomerId = new TextBox();
            txtTotalPrice = new TextBox();
            btnOrder = new Button();
            btnBack = new Button();
            OrderId = new DataGridViewTextBoxColumn();
            ProductId = new DataGridViewTextBoxColumn();
            CustomerId = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            TotalPrice = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // dgvOrders
            // 
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Columns.AddRange(new DataGridViewColumn[] { OrderId, ProductId, CustomerId, Quantity, TotalPrice });
            dgvOrders.Location = new Point(12, 103);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.RowHeadersWidth = 62;
            dgvOrders.Size = new Size(751, 225);
            dgvOrders.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 58);
            label1.Name = "label1";
            label1.Size = new Size(124, 25);
            label1.TabIndex = 1;
            label1.Text = "Search by ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(341, 20);
            label2.Name = "label2";
            label2.Size = new Size(104, 38);
            label2.TabIndex = 2;
            label2.Text = "Orders";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(134, 58);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(150, 31);
            txtSearch.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(651, 53);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 331);
            label3.Name = "label3";
            label3.Size = new Size(180, 25);
            label3.TabIndex = 5;
            label3.Text = "Enter Order Details:";
            // 
            // txtOrderId
            // 
            txtOrderId.Location = new Point(90, 366);
            txtOrderId.Name = "txtOrderId";
            txtOrderId.Size = new Size(154, 31);
            txtOrderId.TabIndex = 6;
            txtOrderId.Text = "Enter Order Id";
            // 
            // txtProductId
            // 
            txtProductId.Location = new Point(90, 404);
            txtProductId.Name = "txtProductId";
            txtProductId.Size = new Size(154, 31);
            txtProductId.TabIndex = 7;
            txtProductId.Text = "Enter Product Id";
            txtProductId.TextChanged += txtProductId_TextChanged;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(269, 367);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(154, 31);
            txtQuantity.TabIndex = 8;
            txtQuantity.Text = "Enter Quantity";
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(269, 407);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(184, 31);
            txtCustomerId.TabIndex = 9;
            txtCustomerId.Text = "Enter Customer Name";
            // 
            // txtTotalPrice
            // 
            txtTotalPrice.Location = new Point(477, 364);
            txtTotalPrice.Name = "txtTotalPrice";
            txtTotalPrice.Size = new Size(136, 31);
            txtTotalPrice.TabIndex = 10;
            txtTotalPrice.Text = "Total Price";
            // 
            // btnOrder
            // 
            btnOrder.Location = new Point(637, 364);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(112, 34);
            btnOrder.TabIndex = 11;
            btnOrder.Text = "Place Order";
            btnOrder.UseVisualStyleBackColor = true;
            btnOrder.Click += btnPlaceOrder_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(637, 404);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 12;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // OrderId
            // 
            OrderId.DataPropertyName = "OrderId";
            OrderId.HeaderText = "Order ID";
            OrderId.MinimumWidth = 8;
            OrderId.Name = "OrderId";
            OrderId.Width = 150;
            // 
            // ProductId
            // 
            ProductId.DataPropertyName = "ProductId";
            ProductId.HeaderText = "Product ID";
            ProductId.MinimumWidth = 8;
            ProductId.Name = "ProductId";
            ProductId.Width = 150;
            // 
            // CustomerId
            // 
            CustomerId.DataPropertyName = "CustomerId";
            CustomerId.HeaderText = "Customer ID";
            CustomerId.MinimumWidth = 8;
            CustomerId.Name = "CustomerId";
            CustomerId.Width = 150;
            // 
            // Quantity
            // 
            Quantity.DataPropertyName = "Quantity";
            Quantity.HeaderText = "Quantity";
            Quantity.MinimumWidth = 8;
            Quantity.Name = "Quantity";
            Quantity.Width = 150;
            // 
            // TotalPrice
            // 
            TotalPrice.DataPropertyName = "TotalPrice";
            TotalPrice.HeaderText = "Total Price";
            TotalPrice.MinimumWidth = 8;
            TotalPrice.Name = "TotalPrice";
            TotalPrice.Width = 150;
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnOrder);
            Controls.Add(txtTotalPrice);
            Controls.Add(txtCustomerId);
            Controls.Add(txtQuantity);
            Controls.Add(txtProductId);
            Controls.Add(txtOrderId);
            Controls.Add(label3);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvOrders);
            Name = "OrderForm";
            Text = "Order";
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrders;
        private Label label1;
        private Label label2;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridViewTextBoxColumn OrderId;
        private DataGridViewTextBoxColumn ProductId;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn TotalPrice;
        private Label label3;
        private TextBox txtOrderId;
        private TextBox txtProductId;
        private TextBox txtQuantity;
        private TextBox txtCustomerId;
        private TextBox txtTotalPrice;
        private Button btnOrder;
        private Button btnBack;
        private DataGridViewTextBoxColumn CustomerId;
    }
}