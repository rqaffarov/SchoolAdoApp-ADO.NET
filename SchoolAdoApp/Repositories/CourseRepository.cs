using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SchoolAdoApp.Models;

namespace SchoolAdoApp.Repositories
{
    public class CourseRepository
    {
        private readonly string _connStr = @"Server=(localdb)\MSSQLLocalDB;Database=SchoolAdoDb;Trusted_Connection=True;";

        public List<Course> GetAll()
        {
            var list = new List<Course>();
            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand("SELECT Id, Title, Credits FROM Courses", conn);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Course
                        {
                            Id = (int)reader["Id"],
                            Title = reader["Title"].ToString(),
                            Credits = (int)reader["Credits"]
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Course course)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand("INSERT INTO Courses (Title, Credits) VALUES (@Title, @Credits)", conn);
                cmd.Parameters.AddWithValue("@Title", course.Title);
                cmd.Parameters.AddWithValue("@Credits", course.Credits);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Course course)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand("UPDATE Courses SET Title = @Title, Credits = @Credits WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", course.Id);
                cmd.Parameters.AddWithValue("@Title", course.Title);
                cmd.Parameters.AddWithValue("@Credits", course.Credits);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand("DELETE FROM Courses WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public int Count()
        {
            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Courses", conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}