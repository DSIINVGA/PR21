using System;
using System.Configuration;
using System.Data.SqlClient;

namespace StudentsApp
{
    public class StudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(string connectionString = null)
        {
            _connectionString = connectionString
                ?? ConfigurationManager.ConnectionStrings["TestDb"]?.ConnectionString
                ?? throw new InvalidOperationException("Строка подключения TestDb не найдена в App.config.");
        }

        public int AddStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "INSERT INTO dbo.Students (FullName, GroupName, AverageGrade) OUTPUT INSERTED.Id VALUES (@FullName, @GroupName, @AverageGrade)", conn))
            {
                cmd.Parameters.AddWithValue("@FullName", student.FullName);
                cmd.Parameters.AddWithValue("@GroupName", student.GroupName);
                cmd.Parameters.AddWithValue("@AverageGrade", student.AverageGrade);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public Student GetStudentById(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "SELECT Id, FullName, GroupName, AverageGrade FROM dbo.Students WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new Student
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        GroupName = reader.GetString(2),
                        AverageGrade = reader.GetDouble(3)
                    };
                }
            }
        }

        public bool UpdateStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Students SET FullName = @FullName, GroupName = @GroupName, AverageGrade = @AverageGrade WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", student.Id);
                cmd.Parameters.AddWithValue("@FullName", student.FullName);
                cmd.Parameters.AddWithValue("@GroupName", student.GroupName);
                cmd.Parameters.AddWithValue("@AverageGrade", student.AverageGrade);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteStudent(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("DELETE FROM dbo.Students WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
