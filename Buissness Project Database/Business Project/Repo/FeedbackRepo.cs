using Business_Project.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Repo
{
    public class FeedbackRepo
    {
        private readonly string DbConnection = "Server=(localdb)\\MSSQLLocalDB;Database=Project1;Trusted_Connection=True;";
        public bool Create(FeedbackModel order)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Feedback (Rating, FeedbackText, CustomerName) VALUES (@Rating, @FeedbackText, @CustomerName)";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@Rating", order.rating);
                cmd.Parameters.AddWithValue("@FeedbackText", order.feedback);
                cmd.Parameters.AddWithValue("@CustomerName", order.name);
                sql.Open();
                int row_affected = cmd.ExecuteNonQuery();
                if (row_affected > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public bool Delete(string name)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Feedback WHERE CustomerName=@CustomerName";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@CustomerName", name);
                sql.Open();
                int row_affected = cmd.ExecuteNonQuery();
                if (row_affected > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public FeedbackModel Find(string name)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Feedback WHERE CustomerName=@CustomerName";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@CustomerName", name);
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    FeedbackModel feedback = new FeedbackModel
                    {
                        rating = Convert.ToSingle(reader["Rating"]),
                        feedback = reader["FeedbackText"].ToString(),
                        name = reader["CustomerName"].ToString()
                    };
                    return feedback;
                }
            }
            return null;
        }
        public List<FeedbackModel> GetAll()
        {
            List<FeedbackModel> feedbackList = new List<FeedbackModel>();
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "SELECT * FROM Feedback";
                SqlCommand cmd = new SqlCommand(query, sql);
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    FeedbackModel feedback = new FeedbackModel
                    {
                        rating = Convert.ToSingle(reader["Rating"]),
                        feedback = reader["FeedbackText"].ToString(),
                        name = reader["CustomerName"].ToString()
                    };
                    feedbackList.Add(feedback);
                }
            }
            return feedbackList;
        }
    }
}
