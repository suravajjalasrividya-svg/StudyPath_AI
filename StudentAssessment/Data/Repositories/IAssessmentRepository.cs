using StudentAssessment.Models;

namespace StudentAssessment.Data.Repositories;

public interface IAssessmentRepository
{
    Task<int> CreateAssessmentAsync(int studentId, Subject subject, GradeLevel grade);
    Task<AssessmentEntity?> GetAssessmentByIdAsync(int id);
    Task<IEnumerable<AssessmentEntity>> GetAssessmentsByStudentIdAsync(int studentId);

    Task AddQuestionsAsync(int assessmentId, IEnumerable<QuestionItem> questions);
    Task UpdateQuestionAnswerAsync(int questionId, string studentAnswer, bool isCorrect);
    Task<IEnumerable<QuestionEntity>> GetQuestionsByAssessmentIdAsync(int assessmentId);

    Task<int> SaveResultAsync(int assessmentId, int totalQuestions, int correctAnswers, double scorePercentage, string performanceLevel);
    Task<AssessmentResultEntity?> GetResultByAssessmentIdAsync(int assessmentId);

    Task SaveTopicAnalysisAsync(int resultId, IEnumerable<TopicAnalysis> weakAreas);
    Task<IEnumerable<TopicAnalysisEntity>> GetTopicAnalysisByResultIdAsync(int resultId);

    Task SaveRecommendationsAsync(int resultId, IEnumerable<int> resourceIds);
    Task CompleteAssessmentAsync(int assessmentId);
}

public class AssessmentEntity
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int Subject { get; set; }
    public int Grade { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Navigation property (populated separately)
    public string? StudentName { get; set; }
}

public class QuestionEntity
{
    public int Id { get; set; }
    public int AssessmentId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public string? StudentAnswer { get; set; }
    public bool? IsCorrect { get; set; }
    public int QuestionOrder { get; set; }
}

public class AssessmentResultEntity
{
    public int Id { get; set; }
    public int AssessmentId { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public decimal ScorePercentage { get; set; }
    public string PerformanceLevel { get; set; } = string.Empty;
    public DateTime CalculatedAt { get; set; }
}

public class TopicAnalysisEntity
{
    public int Id { get; set; }
    public int AssessmentResultId { get; set; }
    public string Topic { get; set; } = string.Empty;
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public decimal Percentage { get; set; }
    public string? Suggestion { get; set; }
}
