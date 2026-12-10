using BusinessProject.Model;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Text;

namespace BusinessProject.Repo
{
    public class FeedbackRepo
    {
        private readonly string DbConnection = "Server=(localdb)\\MSSQLLocalDB;Database=Project1;Trusted_Connection=True;";
        public bool Create(FeedbackModel order)
        {
            using (SqlConnection sql = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Feedback (rating, feedback, name) VALUES (@rating, @feedback, @name)";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@rating", order.rating);
                cmd.Parameters.AddWithValue("@feedback", order.feedback);
                cmd.Parameters.AddWithValue("@name", order.name);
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
                string query = "DELETE FROM Feedback WHERE name=@name";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@name", name);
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
                string query = "SELECT * FROM Feedback WHERE name=@name";
                SqlCommand cmd = new SqlCommand(query, sql);
                cmd.Parameters.AddWithValue("@name", name);
                sql.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    FeedbackModel feedback = new FeedbackModel
                    {
                        rating = Convert.ToSingle(reader["rating"]),
                        feedback = reader["feedback"].ToString(),
                        name = reader["name"].ToString()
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
                        rating = Convert.ToSingle(reader["rating"]),
                        feedback = reader["feedback"].ToString(),
                        name = reader["name"].ToString()
                    };
                    feedbackList.Add(feedback);
                }
            }
            return feedbackList;
        }
    }
}
