using Business_Project.Model;
using Business_Project.UI;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Repo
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
                case AccessoriesModel accessory: ProductType = "Accessory"; Material = accessory.Material; Karat = accessory.Karat.ToString(); break;
                case ApparelModel apparel: ProductType = "Apparel"; Size = apparel.Size; Material = apparel.Material; break;
                case ShoesModel shoe: ProductType = "Shoe"; Size = shoe.Size; Material = shoe.Material; break;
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
                    Material = a.Material;
                    Karat = a.Karat;
                    break;
                case ApparelModel a:
                    ProductType = "Apparel";
                    Size = a.Size;
                    Material = a.Material;
                    break;
                case ShoesModel s:
                    ProductType = "Shoe";
                    Size = s.Size;
                    Material = s.Material;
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
        public List<ProductModel> OrderByAscending()
        {
            List<ProductModel> products = new List<ProductModel>();

            using (SqlConnection con = new SqlConnection(DbConnection))
            {
                con.Open();

                string query = "SELECT * FROM Product ORDER BY Price ASC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(Read(reader));
                        }
                    }
                }
            }

            return products;
        }
        public List<ProductModel> OrderByDescending()
        {
            List<ProductModel> products = new List<ProductModel>();

            using (SqlConnection con = new SqlConnection(DbConnection))
            {
                con.Open();

                string query = "SELECT * FROM Product ORDER BY Price DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(Read(reader));
                        }
                    }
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
                        Material = reader["Material"] == DBNull.Value? null : reader["Material"].ToString(),
                        Karat = reader["Karat"] == DBNull.Value? null : reader["Karat"].ToString()
                    };
                    break;

                case "Apparel":
                    product = new ApparelModel()
                    {
                        Size = reader["Size"] == DBNull.Value? null : reader["Size"].ToString(),
                        Material = reader["Material"] == DBNull.Value? null : reader["Material  "].ToString()
                    };
                    break;

                case "Shoe":
                    product = new ShoesModel()
                    {
                        Size = reader["Size"] == DBNull.Value? null : reader["Size"].ToString(),
                        Material = reader["Material"] == DBNull.Value? null : reader["Material"].ToString()
                    };
                    break;

                default: throw new Exception("Unknown product type");
            }
            product.ProductId = reader["ProductID"].ToString();
            product.ProductName = reader["Name"].ToString();
            product.Price = Convert.ToDecimal(reader["Price"]);
            product.Quantity = Convert.ToInt32(reader["StockQuantity"]);
            return product;
        }
    }

}
