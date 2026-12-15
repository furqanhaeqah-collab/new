using BusinessProject.Model;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Text;

namespace BusinessProject.Repo
{
    public class CustomerRepo
    {
        private readonly string DbConnection = "Server=(localdb)\\MSSQLLocalDB;Database=Project1;Trusted_Connection=True;";
        public bool Create(CustomerModel customer)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Customer (CustomerId, CustomerName, Password) VALUES (@customerId, @name, @password)";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@customerId", customer.CustomerId);
                cmd.Parameters.AddWithValue("@name", customer.CustomerName);
                cmd.Parameters.AddWithValue("@password", customer.Password);
                sql.Open();
                int row_affected = cmd.ExecuteNonQuery();
                if (row_affected > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public bool Find(string customerId, string password)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Customer WHERE CustomerId=@customerId AND Password=@password";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@password", password);
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return true;
                }
            }
            return false;
        }
    }
}
