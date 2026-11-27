
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Practical_10.Models;

namespace Practical_10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public StudentsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            List<Student> students = new List<Student>();

            using SqlConnection con = GetConnection();

            string query = "SELECT * FROM Students";
            using SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Student student = new Student()
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"] == DBNull.Value
                        ? null : reader["Name"].ToString(),
                    Email = reader["Email"].ToString() ?? "",
                    Course = reader["Course"].ToString() ?? ""
                };

                students.Add(student);
            }

            return Ok(students);
        }

        [HttpPost]
        public IActionResult InsertStudent(Student student)
        {
            using SqlConnection con = GetConnection();

            string query = @"INSERT INTO Students (Name, Email, Course)
                            VALUES (@Name, @Email, @Course)";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Name",
                student.Name ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Email",
                student.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Course",
                student.Course ?? (object)DBNull.Value);

            con.Open();
            int rowsAffected = cmd.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                return Ok("Student inserted successfully.");
            }

            return BadRequest("Failed to insert student.");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            using SqlConnection con = GetConnection();

            string query = @"UPDATE Students
                            SET Name = @Name,
                                Email = @Email,
                                Course = @Course
                            WHERE Id = @Id";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Name",
                student.Name ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Email",
                student.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Course",
                student.Course ?? (object)DBNull.Value);

            con.Open();
            int rowsAffected = cmd.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                return Ok("Student updated successfully.");
            }

            return NotFound("Student not found.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            using SqlConnection con = GetConnection();

            string query = "DELETE FROM Students WHERE Id = @Id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            int rowsAffected = cmd.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                return Ok("Student deleted successfully.");
            }

            return NotFound("Student not found.");
        }
    }
}
