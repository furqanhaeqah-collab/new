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
using System.Xml.Linq;

namespace BusinessProject.Forms
{
    public partial class ProductAdminForm : Form
    {
        private ProductService _productService;
        public ProductAdminForm()
        {
            InitializeComponent();
            _productService = new ProductService();
        }
        private void ProductAdminForm_Load(object sender, EventArgs e)
        {
            ConfigureGridColumns();
            LoadAllProducts();
        }
        private void ConfigureGridColumns()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns[0].DataPropertyName = "ProductId";
            dgvProducts.Columns[1].DataPropertyName = "Name";
            dgvProducts.Columns[2].DataPropertyName = "Price";
            dgvProducts.Columns[3].DataPropertyName = "Quantity";
            dgvProducts.Columns[4].DataPropertyName = "Size";
            dgvProducts.Columns[5].DataPropertyName = "Material";
            dgvProducts.Columns[6].DataPropertyName = "Karat";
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
                case "Apparel":
                    if (string.IsNullOrWhiteSpace(size) || string.IsNullOrWhiteSpace(material)) throw new ArgumentException("Size and material are required for Apparel.");
                    return new ApparelModel
                    {
                        ProductId = id,
                        ProductName = name,
                        Price = price,
                        Quantity = quantity,
                        Material = material
                    };
                case "Accessories":
                case "Accessory":
                    if (string.IsNullOrWhiteSpace(karat) || string.IsNullOrWhiteSpace(material)) throw new ArgumentException("Karat and material are required for Accessories.");
                    return new AccessoriesModel
                    {
                        ProductId = id,
                        ProductName = name,
                        Price = price,
                        Karat = karat
                    };
                case "Shoes":
                case "Shoe":
                    if (string.IsNullOrWhiteSpace(size) || string.IsNullOrWhiteSpace(material)) throw new ArgumentException("Size and material are required for Shoes.");
                    return new ShoesModel
                    {
                        ProductId = id,
                        ProductName = name,
                        Price = price,
                        Quantity = quantity,
                        Size = size
                    };
                default: throw new ArgumentException("Category must be 'Apparel', 'Accessories', or 'Shoes'.");
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                ProductModel product = BuildProductFromInputs(requireId: !string.IsNullOrWhiteSpace(GetCleanInput(txtId, "Enter Id")));
                _productService.Add(product);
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
                _productService.Update(product);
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
            string rawId = GetCleanInput(txtSearchProduct, "Enter Id");
            if (string.IsNullOrWhiteSpace(rawId))
            {
                MessageBox.Show("Enter a valid Product ID to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirm = MessageBox.Show($"Delete product ID {rawId}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _productService.Delete(rawId);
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
            string query = txtSearchProduct.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                LoadAllProducts();
            }
            if (string.IsNullOrWhiteSpace(query))
            {
                List<ProductModel> allProducts = _productService.GetAll();
                var filtered = allProducts.Where(p => p.ProductId == query.ToString()).ToList();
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
            txtSize.Text = row.Cells["Size"].Value?.ToString() ?? "";
            txtMaterial.Text = row.Cells["Material"].Value?.ToString() ?? "";
            txtKarat.Text = row.Cells["Karat"].Value?.ToString() ?? "";
        }
        private void LoadAllProducts()
        {
            try
            {
                List<ProductModel> products = _productService.GetAll();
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
                Size = (p is ShoesModel shoes) ? shoes.Size : "-",
                Material = (p is ApparelModel apparel) ? apparel.Material : "-",
                Karat = (p is AccessoriesModel acc) ? acc.Karat.ToString() : "-",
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
            string id = GetCleanInput(txtSearchProduct, "Enter Id");
            if (string.IsNullOrWhiteSpace(id))
            {
                LoadAllProducts();
                return;
            }
            try
            {
                var product = _productService.Find(id);
                if (product != null)
                {
                    dgvProducts.DataSource = null;
                    dgvProducts.Columns.Clear();
                    dgvProducts.AutoGenerateColumns = true;
                    dgvProducts.DataSource = new List<ProductModel> { product };
                }
                else
                {
                    MessageBox.Show($"No product found with ID: {id}", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboardForm adminDashboardForm = new AdminDashboardForm();
            adminDashboardForm.Show();
            this.Close();
        }
    }
}
