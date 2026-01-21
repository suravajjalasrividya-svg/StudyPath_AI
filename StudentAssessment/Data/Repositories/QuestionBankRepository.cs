using Dapper;
using StudentAssessment.Models;

namespace StudentAssessment.Data.Repositories;

public class QuestionBankRepository : IQuestionBankRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public QuestionBankRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<QuestionBankEntity>> GetBySubjectAndGradeAsync(Subject subject, GradeLevel grade)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT * FROM QuestionBank
            WHERE Subject = @Subject AND Grade = @Grade AND IsActive = 1
            ORDER BY Topic, Id";
        return await connection.QueryAsync<QuestionBankEntity>(sql, new { Subject = (int)subject, Grade = (int)grade });
    }

    public async Task<IEnumerable<QuestionBankEntity>> GetAllActiveAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM QuestionBank WHERE IsActive = 1 ORDER BY Subject, Grade, Topic";
        return await connection.QueryAsync<QuestionBankEntity>(sql);
    }

    public async Task<QuestionBankEntity?> GetByIdAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM QuestionBank WHERE Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<QuestionBankEntity>(sql, new { Id = id });
    }
}
