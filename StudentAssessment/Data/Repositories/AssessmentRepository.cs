using Dapper;
using StudentAssessment.Models;

namespace StudentAssessment.Data.Repositories;

public class AssessmentRepository : IAssessmentRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public AssessmentRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> CreateAssessmentAsync(int studentId, Subject subject, GradeLevel grade)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO Assessments (StudentId, Subject, Grade, CreatedAt)
            VALUES (@StudentId, @Subject, @Grade, GETDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return await connection.ExecuteScalarAsync<int>(sql, new
        {
            StudentId = studentId,
            Subject = (int)subject,
            Grade = (int)grade
        });
    }

    public async Task<AssessmentEntity?> GetAssessmentByIdAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT a.*, s.Name AS StudentName
            FROM Assessments a
            INNER JOIN Students s ON a.StudentId = s.Id
            WHERE a.Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<AssessmentEntity>(sql, new { Id = id });
    }

    public async Task<IEnumerable<AssessmentEntity>> GetAssessmentsByStudentIdAsync(int studentId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT a.*, s.Name AS StudentName
            FROM Assessments a
            INNER JOIN Students s ON a.StudentId = s.Id
            WHERE a.StudentId = @StudentId
            ORDER BY a.CreatedAt DESC";
        return await connection.QueryAsync<AssessmentEntity>(sql, new { StudentId = studentId });
    }

    public async Task AddQuestionsAsync(int assessmentId, IEnumerable<QuestionItem> questions)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO AssessmentQuestions (AssessmentId, QuestionText, Topic, CorrectAnswer, QuestionOrder)
            VALUES (@AssessmentId, @QuestionText, @Topic, @CorrectAnswer, @QuestionOrder)";

        var questionParams = questions.Select((q, index) => new
        {
            AssessmentId = assessmentId,
            q.QuestionText,
            q.Topic,
            q.CorrectAnswer,
            QuestionOrder = index + 1
        });

        await connection.ExecuteAsync(sql, questionParams);
    }

    public async Task UpdateQuestionAnswerAsync(int questionId, string studentAnswer, bool isCorrect)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            UPDATE AssessmentQuestions
            SET StudentAnswer = @StudentAnswer, IsCorrect = @IsCorrect
            WHERE Id = @Id";

        await connection.ExecuteAsync(sql, new
        {
            Id = questionId,
            StudentAnswer = studentAnswer,
            IsCorrect = isCorrect
        });
    }

    public async Task<IEnumerable<QuestionEntity>> GetQuestionsByAssessmentIdAsync(int assessmentId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT * FROM AssessmentQuestions
            WHERE AssessmentId = @AssessmentId
            ORDER BY QuestionOrder";
        return await connection.QueryAsync<QuestionEntity>(sql, new { AssessmentId = assessmentId });
    }

    public async Task<int> SaveResultAsync(int assessmentId, int totalQuestions, int correctAnswers, double scorePercentage, string performanceLevel)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO AssessmentResults (AssessmentId, TotalQuestions, CorrectAnswers, ScorePercentage, PerformanceLevel, CalculatedAt)
            VALUES (@AssessmentId, @TotalQuestions, @CorrectAnswers, @ScorePercentage, @PerformanceLevel, GETDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return await connection.ExecuteScalarAsync<int>(sql, new
        {
            AssessmentId = assessmentId,
            TotalQuestions = totalQuestions,
            CorrectAnswers = correctAnswers,
            ScorePercentage = scorePercentage,
            PerformanceLevel = performanceLevel
        });
    }

    public async Task<AssessmentResultEntity?> GetResultByAssessmentIdAsync(int assessmentId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM AssessmentResults WHERE AssessmentId = @AssessmentId";
        return await connection.QueryFirstOrDefaultAsync<AssessmentResultEntity>(sql, new { AssessmentId = assessmentId });
    }

    public async Task SaveTopicAnalysisAsync(int resultId, IEnumerable<TopicAnalysis> weakAreas)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO TopicAnalysis (AssessmentResultId, Topic, TotalQuestions, CorrectAnswers, Percentage, Suggestion)
            VALUES (@AssessmentResultId, @Topic, @TotalQuestions, @CorrectAnswers, @Percentage, @Suggestion)";

        var analysisParams = weakAreas.Select(w => new
        {
            AssessmentResultId = resultId,
            w.Topic,
            w.TotalQuestions,
            w.CorrectAnswers,
            Percentage = w.Percentage,
            w.Suggestion
        });

        await connection.ExecuteAsync(sql, analysisParams);
    }

    public async Task<IEnumerable<TopicAnalysisEntity>> GetTopicAnalysisByResultIdAsync(int resultId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM TopicAnalysis WHERE AssessmentResultId = @ResultId ORDER BY Percentage";
        return await connection.QueryAsync<TopicAnalysisEntity>(sql, new { ResultId = resultId });
    }

    public async Task SaveRecommendationsAsync(int resultId, IEnumerable<int> resourceIds)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO AssessmentRecommendations (AssessmentResultId, ResourceId)
            VALUES (@AssessmentResultId, @ResourceId)";

        var recommendationParams = resourceIds.Select(resourceId => new
        {
            AssessmentResultId = resultId,
            ResourceId = resourceId
        });

        await connection.ExecuteAsync(sql, recommendationParams);
    }

    public async Task CompleteAssessmentAsync(int assessmentId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "UPDATE Assessments SET CompletedAt = GETDATE() WHERE Id = @Id";
        await connection.ExecuteAsync(sql, new { Id = assessmentId });
    }
}
