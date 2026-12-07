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
    public partial class ProductCustomerForm : Form
    {
        private ProductService _productService;
        public ProductCustomerForm()
        {
            InitializeComponent();
            _productService = new ProductService();
        }
        private void ProductCustomerForm_Load(object sender, EventArgs e)
        {
            ConfigureGridColumns();
            LoadAllProducts();
        }
        private void ConfigureGridColumns()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.ReadOnly = true;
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
        private void txtSearchId_TextChanged(object sender, EventArgs e)
        {
            string query = txtSearchProduct.Text.Trim();

            if (string.IsNullOrEmpty(query))
            {
                LoadAllProducts();
                return;
            }
            if (int.TryParse(query, out int searchId))
            {
                try
                {
                    List<ProductModel> allProducts = _productService.GetAll();
                    var filtered = allProducts.Where(p => p.ProductId == searchId.ToString()).ToList();
                    BindProductsToGrid(filtered);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Search failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            txtSearchProduct.Clear();
            LoadAllProducts();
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
                Size = (p is ApparelModel apparel) ? apparel.Size : "-",
                Material = (p is ShoesModel shoes) ? shoes.Material : "-",
                Karat = (p is AccessoriesModel acc) ? acc.Karat.ToString() : "-"
            }).ToList();

            dgvProducts.DataSource = gridRows;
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
                ProductModel product = _productService.Find(productId.ToString());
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
    }
}
