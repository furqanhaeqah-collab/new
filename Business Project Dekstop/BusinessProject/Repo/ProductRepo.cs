using BusinessProject.Model;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Text;

namespace BusinessProject.Repo
{
    public class ProductRepo
    {
        private readonly string DbConnection = "Server=(localdb)\\MSSQLLocalDB;Database=Project1;Trusted_Connection=True;";
        public bool Create(ProductModel product)
        {
            string ProductType;
            string Size = null;
            string Material = null;
            string Karat = null;
            switch (product)
            {
                case AccessoriesModel accessory: ProductType = "Accessory"; Karat = accessory.Karat.ToString(); break;
                case ApparelModel apparel: ProductType = "Apparel"; Material = apparel.Material; break;
                case ShoesModel shoe: ProductType = "Shoe"; Size = shoe.Size; break;
                default: throw new ArgumentException("Invalid product type");
            }
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = @"INSERT INTO Product (ProductId, ProductName, Price, Quantity, ProductType, Size, Material, Karat) VALUES (@ProductId, @ProductName, @Price, @Quantity, @ProductType, @Size, @Material, @Karat)";
                using (SqlCommand cmd = new SqlCommand(query, sql))
                {
                    cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                    cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                    cmd.Parameters.AddWithValue("@ProductType", ProductType);
                    cmd.Parameters.AddWithValue("@Size", (object)Size ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Material", (object)Material ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Karat", (object)Karat ?? DBNull.Value);
                    sql.Open();
                    int row_affected = cmd.ExecuteNonQuery();
                    if (row_affected > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
        }
        public bool Update(ProductModel product)
        {
            string ProductType = "";
            string Size = null;
            string Material = null;
            string Karat = null;
            switch (product)
            {
                case AccessoriesModel a:
                    ProductType = "Accessory";
                    Karat = a.Karat;
                    break;
                case ApparelModel a:
                    ProductType = "Apparel";
                    Material = a.Material;
                    break;
                case ShoesModel s:
                    ProductType = "Shoe";
                    Size = s.Size;
                    break;

                default: throw new ArgumentException("Invalid product type");
            }
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = @"UPDATE Product SET ProductName = @ProductName, Price = @Price, Quantity = @Quantity, ProductType = @ProductType, Size = @Size, Material = @Material, Karat = @Karat WHERE ProductId = @ProductId";
                using (SqlCommand cmd = new SqlCommand(query, sql))
                {
                    cmd.Parameters.AddWithValue("@ProductID", product.ProductId);
                    cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                    cmd.Parameters.AddWithValue("@ProductType", ProductType);
                    cmd.Parameters.AddWithValue("@Size", (object)Size ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Material", (object)Material ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Karat", (object)Karat ?? DBNull.Value);
                    int rows = cmd.ExecuteNonQuery();
                    sql.Open();
                    int row_affected = cmd.ExecuteNonQuery();
                    if (row_affected > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
        }
        public bool Delete(string name)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Product WHERE ProductId=@ProductId";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@ProductId", name);
                sql.Open();
                int row_affected = cmd.ExecuteNonQuery();
                if (row_affected > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public ProductModel Find(string id)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Product WHERE ProductId=@ProductId";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@ProductId", id);
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return Read(reader);
                }
            }
            return null;
        }
        public decimal GetProductPrice(string productId)
        {
            decimal price = 0;
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT Price FROM Products WHERE ProductId = @ProductId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductId", productId);
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    price = Convert.ToDecimal(result);
                }
            }
            return price;
        }
        public List<ProductModel> GetAll()
        {
            List<ProductModel> products = new List<ProductModel>();
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Product";
                SqlCommand cmd = new SqlCommand(query, sql);
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ProductModel product = Read(reader);
                    products.Add(product);
                }
            }
            return products;
        }
        private ProductModel Read(SqlDataReader reader)
        {
            string ProductType = reader["ProductType"].ToString();
            ProductModel product;
            switch (ProductType)
            {
                case "Accessory":
                    product = new AccessoriesModel()
                    {
                        Karat = reader["Karat"] == DBNull.Value ? null : reader["Karat"].ToString()
                    };
                    break;

                case "Apparel":
                    product = new ApparelModel()
                    {
                        Material = reader["Material"] == DBNull.Value ? null : reader["Material"].ToString()
                    };
                    break;

                case "Shoe":
                    product = new ShoesModel()
                    {
                        Size = reader["Size"] == DBNull.Value ? null : reader["Size"].ToString()
                    };
                    break;

                default: throw new Exception("Unknown product type");
            }
            product.ProductId = reader["ProductId"].ToString();
            product.ProductName = reader["ProductName"].ToString();
            product.Price = Convert.ToDecimal(reader["Price"]);
            product.Quantity = Convert.ToInt32(reader["Quantity"]);
            return product;
        }
    }
}
