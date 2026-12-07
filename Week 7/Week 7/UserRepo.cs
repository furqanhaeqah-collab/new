using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_7
{
    public class UserRepo
    {
        private readonly string DbConnection = "Server=(localdb)\\MSSQLLocalDB;Database=Week7;Trusted_Connection=True;";
        public bool CreateUser(UserModel user)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Week7Task1 (Name, Age, Contact, FavoriteColor, FavoriteMovie) VALUES (@Name, @Age, @Contact, @FavoriteColor, @FavoriteMovie)";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@Name", user.Name);
                cmd.Parameters.AddWithValue("@Age", user.Age);
                cmd.Parameters.AddWithValue("@Contact", user.Contact);
                cmd.Parameters.AddWithValue("@FavoriteColor", user.FavoriteColor);
                cmd.Parameters.AddWithValue("@FavoriteMovie", user.FavoriteMovie);
                sql.Open();
                int row_affected = cmd.ExecuteNonQuery();
                if (row_affected > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public UserModel GetObject()
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "SELECT Name,Age,Contact,FavoriteColor,FavoriteMovie FROM Week7Task1";
                SqlCommand cmd = new SqlCommand(query, sql);
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    UserModel user = new UserModel
                    {
                        Name = reader["Name"].ToString(),
                        Age = int.Parse(reader["Age"].ToString()),
                        Contact = int.Parse(reader["Contact"].ToString()),
                        FavoriteColor = reader["FavoriteColor"].ToString(),
                        FavoriteMovie = reader["FavoriteMovie"].ToString()
                    };
                    return user;
                }
            }
            return null;
        }

    }
}
