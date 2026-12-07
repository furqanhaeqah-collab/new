using Business_Project.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Repo
{
    public class OrderRepo
    {
        private readonly string DbConnection = "Server=(localdb)\\MSSQLLocalDB;Database=Project1;Trusted_Connection=True;";
        public bool Create(OrderModel order)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Order (OrderId, ProductId, CustomerId, Quantity, TotalPrice) VALUES (@OrderId, @ProductId, @CustomerId, @Quantity, @TotalPrice)";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@OrderId", order.OrderId);
                cmd.Parameters.AddWithValue("@ProductId", order.ProductId);
                cmd.Parameters.AddWithValue("@CustomerId", order.CustomerId);
                cmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                cmd.Parameters.AddWithValue("@TotalPrice", order.TotalPrice);
                sql.Open();
                int row_affected = cmd.ExecuteNonQuery();
                if (row_affected > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public bool Delete(string orderId)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Order WHERE OrderId=@OrderId";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                sql.Open();
                int row_affected = cmd.ExecuteNonQuery();
                if (row_affected > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public List<OrderModel> GetAll()
        {
            List<OrderModel> orders = new List<OrderModel>();
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Order";
                SqlCommand cmd = new SqlCommand(query, sql);
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    OrderModel order = new OrderModel
                    {
                        OrderId = reader["OrderId"].ToString(),
                        ProductId = reader["ProductId"].ToString(),
                        CustomerId = reader["CustomerId"].ToString(),
                        Quantity = Convert.ToInt32(reader["Quantity"]),
                        TotalPrice = Convert.ToSingle(reader["TotalPrice"])
                    };
                    orders.Add(order);
                }
            }
            return orders;
        }
        public OrderModel Find(string orderId)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Order WHERE OrderId=@OrderId";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    OrderModel order = new OrderModel
                    {
                        OrderId = reader["OrderId"].ToString(),
                        ProductId = reader["ProductId"].ToString(),
                        CustomerId = reader["CustomerId"].ToString(),
                        Quantity = Convert.ToInt32(reader["Quantity"]),
                        TotalPrice = Convert.ToSingle(reader["TotalPrice"])
                    };
                    return order;
                }
            }
            return null;
        }
    }
}
