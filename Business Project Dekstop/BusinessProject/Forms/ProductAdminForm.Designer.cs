namespace BusinessProject.Forms
{
    partial class ProductAdminForm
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
            components = new System.ComponentModel.Container();
            txtSearchProduct = new TextBox();
            label1 = new Label();
            dgvProducts = new DataGridView();
            productRepoBindingSource = new BindingSource(components);
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label2 = new Label();
            txtId = new TextBox();
            txtName = new TextBox();
            txtPrice = new TextBox();
            txtQuantity = new TextBox();
            txtCategory = new TextBox();
            txtSize = new TextBox();
            txtMaterial = new TextBox();
            txtKarat = new TextBox();
            label3 = new Label();
            btnSearch = new Button();
            btnBack = new Button();
            btnViewAll = new Button();
            ProductId = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Size = new DataGridViewTextBoxColumn();
            Material = new DataGridViewTextBoxColumn();
            Karat = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productRepoBindingSource).BeginInit();
            SuspendLayout();
            // 
            // txtSearchProduct
            // 
            txtSearchProduct.Location = new Point(128, 96);
            txtSearchProduct.Name = "txtSearchProduct";
            txtSearchProduct.Size = new Size(612, 31);
            txtSearchProduct.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 68);
            label1.Name = "label1";
            label1.Size = new Size(208, 25);
            label1.TabIndex = 2;
            label1.Text = "Search Product(by ID): ";
            // 
            // dgvProducts
            // 
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.BackgroundColor = SystemColors.ControlLight;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { ProductId, ProductName, Price, Quantity, Size, Material, Karat });
            dgvProducts.DataSource = productRepoBindingSource;
            dgvProducts.Location = new Point(12, 146);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowHeadersWidth = 62;
            dgvProducts.ShowCellErrors = false;
            dgvProducts.Size = new Size(1037, 225);
            dgvProducts.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(1081, 219);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 34);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(1081, 281);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 34);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1081, 337);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 34);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(326, 36);
            label2.Name = "label2";
            label2.Size = new Size(263, 32);
            label2.TabIndex = 8;
            label2.Text = "Product Management";
            // 
            // txtId
            // 
            txtId.Location = new Point(52, 433);
            txtId.Name = "txtId";
            txtId.Size = new Size(177, 31);
            txtId.TabIndex = 9;
            txtId.Text = "Enter Id";
            // 
            // txtName
            // 
            txtName.Location = new Point(52, 519);
            txtName.Name = "txtName";
            txtName.Size = new Size(177, 31);
            txtName.TabIndex = 10;
            txtName.Text = "Enter Name";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(280, 433);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(176, 31);
            txtPrice.TabIndex = 11;
            txtPrice.Text = "Enter Price";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(280, 519);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(176, 31);
            txtQuantity.TabIndex = 12;
            txtQuantity.Text = "Enter Quantity";
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(510, 433);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(188, 31);
            txtCategory.TabIndex = 13;
            txtCategory.Text = "Enter Category";
            // 
            // txtSize
            // 
            txtSize.Location = new Point(510, 519);
            txtSize.Name = "txtSize";
            txtSize.Size = new Size(188, 31);
            txtSize.TabIndex = 14;
            txtSize.Text = "Enter Size";
            // 
            // txtMaterial
            // 
            txtMaterial.Location = new Point(741, 433);
            txtMaterial.Name = "txtMaterial";
            txtMaterial.Size = new Size(186, 31);
            txtMaterial.TabIndex = 15;
            txtMaterial.Text = "Enter Material";
            // 
            // txtKarat
            // 
            txtKarat.Location = new Point(741, 519);
            txtKarat.Name = "txtKarat";
            txtKarat.Size = new Size(186, 31);
            txtKarat.TabIndex = 16;
            txtKarat.Text = "Enter Karat";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 386);
            label3.Name = "label3";
            label3.Size = new Size(197, 25);
            label3.TabIndex = 17;
            label3.Text = "Enter Product Details:";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(815, 93);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(140, 34);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(1060, 532);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(140, 34);
            btnBack.TabIndex = 19;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnViewAll
            // 
            btnViewAll.Location = new Point(1081, 158);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(140, 34);
            btnViewAll.TabIndex = 20;
            btnViewAll.Text = "View All";
            btnViewAll.UseVisualStyleBackColor = true;
            btnViewAll.Click += btnViewAll_Click;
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
            // ProductAdminForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1233, 606);
            Controls.Add(btnViewAll);
            Controls.Add(btnBack);
            Controls.Add(btnSearch);
            Controls.Add(label3);
            Controls.Add(txtKarat);
            Controls.Add(txtMaterial);
            Controls.Add(txtSize);
            Controls.Add(txtCategory);
            Controls.Add(txtQuantity);
            Controls.Add(txtPrice);
            Controls.Add(txtName);
            Controls.Add(txtId);
            Controls.Add(label2);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dgvProducts);
            Controls.Add(label1);
            Controls.Add(txtSearchProduct);
            Name = "ProductAdminForm";
            Text = "Product Records";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)productRepoBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtSearchProduct;
        private Label label1;
        private DataGridView dgvProducts;
        private BindingSource productRepoBindingSource;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label2;
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtPrice;
        private TextBox txtQuantity;
        private TextBox txtCategory;
        private TextBox txtSize;
        private TextBox txtMaterial;
        private TextBox txtKarat;
        private Label label3;
        private Button btnSearch;
        private Button btnBack;
        private Button btnViewAll;
        private DataGridViewTextBoxColumn ProductId;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn Size;
        private DataGridViewTextBoxColumn Material;
        private DataGridViewTextBoxColumn Karat;
    }
}