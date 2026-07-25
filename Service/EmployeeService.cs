using Microsoft.Data.SqlClient;
using SkillHub.API.Models;
using SkillHub.API.Repository;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace SkillHub.API.Service
{
    public class EmployeeService : IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }


        public async Task<List<Employee>> GetAll()
        {
            var employees = new List<Employee>();
            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand("SELECT * FROM Employees", conn);
            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                employees.Add(new Employee
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"]?.ToString() ?? string.Empty,
                    Position = reader["Position"]?.ToString() ?? string.Empty
                });
            }
            return employees;
        }
        public async Task Add(Employee emp)
        {
            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand("AddEmployee", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Position", emp.Position);
            //cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task Update(Employee emp)
        {

             Validate(emp);
            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand("UPDATE Employees SET Name = @Name, Position = @Position WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", emp.Id);
            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Position", emp.Position);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        private void Validate(Employee emp)
        {
            var context = new ValidationContext(emp);
            Validator.ValidateObject(emp, context, true);
        }

        public async Task Delete(int id)
        {
            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand("DELETE FROM Employees WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

    }
}
