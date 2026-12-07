using BusinessProject.Model;
using BusinessProject.Repo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BusinessProject.Forms
{
    public partial class ProductAdminForm : Form
    {
        private ProductRepo _productRepo;
        public ProductAdminForm()
        {
            InitializeComponent();
            _productRepo = new ProductRepo();
        }
        private void ProductAdminForm_Load(object sender, EventArgs e)
        {
            ConfigureGridColumns();
            LoadAllProducts();
        }
        private void ConfigureGridColumns()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Id", DataPropertyName = "Id" });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Name", DataPropertyName = "Name" });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Price", DataPropertyName = "Price" });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Quantity", DataPropertyName = "Quantity" });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Category", HeaderText = "Category", DataPropertyName = "Category" });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Size", HeaderText = "Size", DataPropertyName = "Size" });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Material", HeaderText = "Material", DataPropertyName = "Material" });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Karat", HeaderText = "Karat", DataPropertyName = "Karat" });
        }
        private ProductModel BuildProductFromInputs(bool requireId)
        {
            string id = GetCleanInput(txtId, "Enter Id");
            string name = GetCleanInput(txtName, "Enter Name");
            string category = GetCleanInput(txtCategory, "Enter Category");
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category)) throw new ArgumentException("Product Name and Category are required.");
            if (!decimal.TryParse(GetCleanInput(txtPrice, "Enter Price"), out decimal price) || price < 0) throw new ArgumentException("Please enter a valid Price.");
            if (!int.TryParse(GetCleanInput(txtQuantity, "Enter Quantity"), out int quantity) || quantity < 0) throw new ArgumentException("Please enter a valid Quantity.");
            string size = GetCleanInput(txtSize, "Enter Size");
            string material = GetCleanInput(txtMaterial, "Enter Material");
            string karat = GetCleanInput(txtKarat, "Enter Karat");
            switch (category.Trim().ToLower())
            {
                case "apparel":
                    if (string.IsNullOrWhiteSpace(size)) throw new ArgumentException("Size is required for Apparel.");
                    return new ApparelModel
                    {
                        ProductId = id,
                        ProductName = name,
                        Price = price,
                        Quantity = quantity,
                        Size = size
                    };

                case "accessories":
                case "accessory":
                    if (string.IsNullOrWhiteSpace(karat))
                        throw new ArgumentException("Karat is required for Accessories.");
                    return new AccessoriesModel
                    {
                        ProductId = id,
                        ProductName = name,
                        Price = price,
                        Karat = karat
                    };

                case "shoes":
                case "shoe":
                    if (string.IsNullOrWhiteSpace(material))
                        throw new ArgumentException("Material is required for Shoes.");
                    return new ShoesModel
                    {
                        ProductId = id,
                        ProductName = name,
                        Price = price,
                        Quantity = quantity,
                        Material = material
                    };
                default:
                    throw new ArgumentException("Category must be 'Apparel', 'Accessories', or 'Shoes'.");
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                ProductModel product = BuildProductFromInputs(requireId: !string.IsNullOrWhiteSpace(GetCleanInput(txtId, "Enter Id")));
                _productRepo.Create(product);
                MessageBox.Show($"Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Add Product Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                ProductModel product = BuildProductFromInputs(requireId: true);
                _productRepo.Update(product);
                MessageBox.Show("Product updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Update Product Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string rawId = GetCleanInput(txtId, "Enter Id");
            if (!int.TryParse(rawId, out int id))
            {
                MessageBox.Show("Enter a valid Product ID to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirm = MessageBox.Show($"Delete product ID {id}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _productRepo.Delete(id.ToString());
                    MessageBox.Show("Product deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadAllProducts();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadAllProducts();
        }
        private void txtSearchId_TextChanged(object sender, EventArgs e)
        {
            string query = txtId.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                LoadAllProducts();
                return;
            }
            if (int.TryParse(query, out int searchId))
            {
                List<ProductModel> allProducts = _productRepo.GetAll();
                var filtered = allProducts.Where(p => p.ProductId == searchId.ToString()).ToList();
                BindProductsToGrid(filtered);
            }
        }
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["Id"].Value?.ToString() ?? "";
            txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
            txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";
            txtQuantity.Text = row.Cells["Quantity"].Value?.ToString() ?? "";
            txtCategory.Text = row.Cells["Category"].Value?.ToString() ?? "";
            txtSize.Text = row.Cells["Size"].Value?.ToString() ?? "";
            txtMaterial.Text = row.Cells["Material"].Value?.ToString() ?? "";
            txtKarat.Text = row.Cells["Karat"].Value?.ToString() ?? "";
        }
        private void LoadAllProducts()
        {
            try
            {
                List<ProductModel> products = _productRepo.GetAll();
                BindProductsToGrid(products);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BindProductsToGrid(List<ProductModel> products)
        {
            var gridRows = products.Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.Price,
                p.Quantity,
                Size = (p is ApparelModel apparel) ? apparel.Size : "-",
                Material = (p is ShoesModel shoes) ? shoes.Material : "-",
                Karat = (p is AccessoriesModel acc) ? acc.Karat.ToString() : "-"
            }).ToList();
            dgvProducts.DataSource = gridRows;
        }
        private string GetCleanInput(TextBox box, string placeholder)
        {
            string val = box.Text.Trim();
            return val.Equals(placeholder, StringComparison.OrdinalIgnoreCase) ? string.Empty : val;
        }
        private void ClearFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtCategory.Clear();
            txtSize.Clear();
            txtMaterial.Clear();
            txtKarat.Clear();
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchInput = txtSearchProduct.Text.Trim();
            if (string.IsNullOrEmpty(searchInput))
            {
                LoadAllProducts();
                return;
            }
            if (!int.TryParse(searchInput, out int productId))
            {
                MessageBox.Show("Please enter a valid Product ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                ProductModel product = _productRepo.Find(productId.ToString());
                dgvProducts.Rows.Clear();
                if (product != null)
                {
                    string size = (product as ApparelModel)?.Size ?? (product as ShoesModel)?.Size ?? "";
                    string material = (product as ShoesModel)?.Material ?? (product as AccessoriesModel)?.Material ?? "";
                    string karat = (product as AccessoriesModel)?.Karat ?? "";
                    dgvProducts.Rows.Add(
                        product.ProductId,
                        product.ProductName,
                        product.Price,
                        product.Quantity,
                        size,
                        material,
                        karat
                    );
                }
                else
                {
                    MessageBox.Show($"No product found with ID {productId}.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboardForm adminDashboardForm = new AdminDashboardForm();
            adminDashboardForm.Show();
            this.Close();
        }

        private void txtCategory_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
