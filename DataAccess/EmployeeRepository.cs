using Microsoft.Data.SqlClient;
using Employee_Leave_Management.Models;

namespace Employee_Leave_Management.DataAccess
{
    public class EmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DefaultConnection")!;
        }

        public void AddEmployee(Employee emp)
        {
            using var conn = new SqlConnection(_connectionString);
            string query = @"INSERT INTO Employees 
                            (EmployeeName, Email, Department) 
                            VALUES (@Name, @Email, @Dept)";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", emp.EmployeeName);
            cmd.Parameters.AddWithValue("@Email", emp.Email);
            cmd.Parameters.AddWithValue("@Dept", emp.Department);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Employee> GetAllEmployees()
        {
            var list = new List<Employee>();
            using var conn = new SqlConnection(_connectionString);
            string query = "SELECT * FROM Employees";
            using var cmd = new SqlCommand(query, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Employee
                {
                    EmployeeId = (int)reader["EmployeeId"],
                    EmployeeName = reader["EmployeeName"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    Department = reader["Department"].ToString()!
                });
            }
            return list;
        }

        public Employee? GetEmployeeById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            string query = "SELECT * FROM Employees WHERE EmployeeId = @Id";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Employee
                {
                    EmployeeId = (int)reader["EmployeeId"],
                    EmployeeName = reader["EmployeeName"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    Department = reader["Department"].ToString()!
                };
            }
            return null;
        }

        public void UpdateEmployee(int id, Employee emp)
        {
            using var conn = new SqlConnection(_connectionString);
            string query = @"UPDATE Employees 
                            SET EmployeeName=@Name, Email=@Email, Department=@Dept 
                            WHERE EmployeeId=@Id";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", emp.EmployeeName);
            cmd.Parameters.AddWithValue("@Email", emp.Email);
            cmd.Parameters.AddWithValue("@Dept", emp.Department);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteEmployee(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            string query = "DELETE FROM Employees WHERE EmployeeId = @Id";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public bool EmployeeExists(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            string query = "SELECT COUNT(1) FROM Employees WHERE EmployeeId = @Id";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}