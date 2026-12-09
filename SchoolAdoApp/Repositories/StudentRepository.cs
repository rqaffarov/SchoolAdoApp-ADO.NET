using System.Collections.Generic;
using System.Data.SqlClient;
using SchoolAdoApp.Models;

namespace SchoolAdoApp.Repositories
{
    public class StudentRepository
    {
        private readonly string _connStr = @"Server=(localdb)\MSSQLLocalDB;Database=SchoolAdoDb;Trusted_Connection=True;";

        public List<Student> GetAll()
        {
            var list = new List<Student>();
            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand("SELECT Id, FirstName, LastName, Age, Email FROM Students", conn);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Student
                        {
                            Id = (int)reader["Id"],
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Age = (int)reader["Age"],
                            Email = reader["Email"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Student student)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand(
                    "INSERT INTO Students (FirstName, LastName, Age, Email) VALUES (@FirstName, @LastName, @Age, @Email)", conn);
                cmd.Parameters.AddWithValue("@FirstName", student.FirstName);
                cmd.Parameters.AddWithValue("@LastName", student.LastName);
                cmd.Parameters.AddWithValue("@Age", student.Age);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}