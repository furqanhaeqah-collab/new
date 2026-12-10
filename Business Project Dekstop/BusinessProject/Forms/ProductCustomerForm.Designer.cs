namespace BusinessProject.Forms
{
    partial class ProductCustomerForm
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
            txtSearchProduct = new TextBox();
            btnView = new Button();
            dgvProducts = new DataGridView();
            ProductId = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            ProductType = new DataGridViewTextBoxColumn();
            Size = new DataGridViewTextBoxColumn();
            Material = new DataGridViewTextBoxColumn();
            Karat = new DataGridViewTextBoxColumn();
            label2 = new Label();
            btnSearchProduct = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 67);
            label1.Name = "label1";
            label1.Size = new Size(86, 28);
            label1.TabIndex = 0;
            label1.Text = "Enter Id:";
            // 
            // txtSearchProduct
            // 
            txtSearchProduct.Location = new Point(113, 65);
            txtSearchProduct.Name = "txtSearchProduct";
            txtSearchProduct.Size = new Size(301, 31);
            txtSearchProduct.TabIndex = 1;
            // 
            // btnView
            // 
            btnView.Location = new Point(637, 61);
            btnView.Name = "btnView";
            btnView.Size = new Size(150, 34);
            btnView.TabIndex = 2;
            btnView.Text = "View All";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnViewAll_Click;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { ProductId, ProductName, Price, Quantity, ProductType, Size, Material, Karat });
            dgvProducts.Location = new Point(36, 112);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowHeadersWidth = 62;
            dgvProducts.Size = new Size(1204, 225);
            dgvProducts.TabIndex = 3;
            // 
            // ProductId
            // 
            ProductId.DataPropertyName = "ProductId";
            ProductId.HeaderText = "Id";
            ProductId.MinimumWidth = 8;
            ProductId.Name = "ProductId";
            ProductId.Width = 150;
            // 
            // ProductName
            // 
            ProductName.DataPropertyName = "ProductName";
            ProductName.HeaderText = "Name";
            ProductName.MinimumWidth = 8;
            ProductName.Name = "ProductName";
            ProductName.Width = 150;
            // 
            // Price
            // 
            Price.DataPropertyName = "Price";
            Price.HeaderText = "Price";
            Price.MinimumWidth = 8;
            Price.Name = "Price";
            Price.Width = 150;
            // 
            // Quantity
            // 
            Quantity.DataPropertyName = "Quantity";
            Quantity.HeaderText = "Quantity";
            Quantity.MinimumWidth = 8;
            Quantity.Name = "Quantity";
            Quantity.Width = 150;
            // 
            // ProductType
            // 
            ProductType.DataPropertyName = "ProductType";
            ProductType.HeaderText = "Category";
            ProductType.MinimumWidth = 8;
            ProductType.Name = "ProductType";
            ProductType.Width = 150;
            // 
            // Size
            // 
            Size.DataPropertyName = "Size";
            Size.HeaderText = "Size";
            Size.MinimumWidth = 8;
            Size.Name = "Size";
            Size.Width = 150;
            // 
            // Material
            // 
            Material.DataPropertyName = "Material";
            Material.HeaderText = "Material";
            Material.MinimumWidth = 8;
            Material.Name = "Material";
            Material.Width = 150;
            // 
            // Karat
            // 
            Karat.DataPropertyName = "Karat";
            Karat.HeaderText = "Karat";
            Karat.MinimumWidth = 8;
            Karat.Name = "Karat";
            Karat.Width = 150;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(246, 18);
            label2.Name = "label2";
            label2.Size = new Size(190, 32);
            label2.TabIndex = 4;
            label2.Text = "Product Report";
            // 
            // btnSearchProduct
            // 
            btnSearchProduct.Location = new Point(465, 61);
            btnSearchProduct.Name = "btnSearchProduct";
            btnSearchProduct.Size = new Size(150, 34);
            btnSearchProduct.TabIndex = 5;
            btnSearchProduct.Text = "Search";
            btnSearchProduct.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(808, 61);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 34);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // ProductCustomerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1252, 395);
            Controls.Add(btnBack);
            Controls.Add(btnSearchProduct);
            Controls.Add(label2);
            Controls.Add(dgvProducts);
            Controls.Add(btnView);
            Controls.Add(txtSearchProduct);
            Controls.Add(label1);
            Name = "ProductCustomerForm";
            Text = "Product Report";
            Click += btnSearch_Click;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSearchProduct;
        private Button btnView;
        private DataGridView dgvProducts;
        private Label label2;
        private Button btnSearchProduct;
        private DataGridViewTextBoxColumn ProductId;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn ProductType;
        private DataGridViewTextBoxColumn Size;
        private DataGridViewTextBoxColumn Material;
        private DataGridViewTextBoxColumn Karat;
        private Button btnBack;
    }
}