using Dapper;
using StudentAssessment.Models;

namespace StudentAssessment.Data.Repositories;

public class ResourceRepository : IResourceRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ResourceRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<ResourceEntity>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM EducationalResources WHERE IsActive = 1 ORDER BY Title";
        return await connection.QueryAsync<ResourceEntity>(sql);
    }

    public async Task<IEnumerable<ResourceEntity>> GetBySubjectAndGradeAsync(Subject subject, GradeLevel grade)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT * FROM EducationalResources
            WHERE IsActive = 1
              AND Subject = @Subject
              AND MinGrade <= @Grade
              AND MaxGrade >= @Grade
            ORDER BY Title";

        return await connection.QueryAsync<ResourceEntity>(sql, new
        {
            Subject = (int)subject,
            Grade = (int)grade
        });
    }

    public async Task<IEnumerable<ResourceEntity>> GetByTopicAsync(Subject subject, GradeLevel grade, string topic)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT * FROM EducationalResources
            WHERE IsActive = 1
              AND Subject = @Subject
              AND MinGrade <= @Grade
              AND MaxGrade >= @Grade
              AND (Topic = @Topic OR Topic = 'General Math' OR Topic = 'General ELA')
            ORDER BY
                CASE WHEN Topic = @Topic THEN 0 ELSE 1 END,
                Title";

        return await connection.QueryAsync<ResourceEntity>(sql, new
        {
            Subject = (int)subject,
            Grade = (int)grade,
            Topic = topic
        });
    }

    public async Task<ResourceEntity?> GetByIdAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM EducationalResources WHERE Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<ResourceEntity>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(EducationalResource resource)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO EducationalResources (Title, Description, Url, Type, Topic, Source, Subject, MinGrade, MaxGrade, IsActive, CreatedAt)
            VALUES (@Title, @Description, @Url, @Type, @Topic, @Source, @Subject, @MinGrade, @MaxGrade, 1, GETDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return await connection.ExecuteScalarAsync<int>(sql, new
        {
            resource.Title,
            resource.Description,
            resource.Url,
            resource.Type,
            resource.Topic,
            resource.Source,
            Subject = (int)resource.Subject,
            MinGrade = (int)resource.MinGrade,
            MaxGrade = (int)resource.MaxGrade
        });
    }
}
