using Dapper;
using StudentAssessment.Models;

namespace StudentAssessment.Data.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public StudentRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> CreateAsync(string name, GradeLevel grade)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO Students (Name, Grade, CreatedAt, UpdatedAt)
            VALUES (@Name, @Grade, GETDATE(), GETDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return await connection.ExecuteScalarAsync<int>(sql, new { Name = name, Grade = (int)grade });
    }

    public async Task<StudentEntity?> GetByIdAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM Students WHERE Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<StudentEntity>(sql, new { Id = id });
    }

    public async Task<StudentEntity?> GetByNameAsync(string name)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM Students WHERE Name = @Name";
        return await connection.QueryFirstOrDefaultAsync<StudentEntity>(sql, new { Name = name });
    }

    public async Task<IEnumerable<StudentEntity>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM Students ORDER BY Name";
        return await connection.QueryAsync<StudentEntity>(sql);
    }
}
