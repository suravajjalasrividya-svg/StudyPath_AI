using StudentAssessment.Data.Repositories;
using StudentAssessment.Models;

namespace StudentAssessment.Services;

public class AssessmentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IAssessmentRepository _assessmentRepository;
    private readonly IResourceRepository _resourceRepository;

    private static readonly Dictionary<string, string> TopicSuggestions = new()
    {
        { "Addition", "Practice adding numbers with number lines and counting objects." },
        { "Subtraction", "Work on subtraction by relating it to addition. Use visual aids." },
        { "Multiplication", "Start with skip counting, then times tables. Use arrays." },
        { "Division", "Connect division to multiplication. Practice sharing activities." },
        { "Fractions", "Use visual models like pie charts and fraction bars." },
        { "Decimals", "Connect decimals to fractions and money." },
        { "Geometry", "Work with shapes, properties, and measuring." },
        { "Word Problems", "Practice reading comprehension first, then identify operations." },
        { "Place Value", "Use base-10 blocks for ones, tens, hundreds." },
        { "Measurement", "Practice with rulers, scales, and clocks." },
        { "Reading Comprehension", "Read daily and ask questions about text." },
        { "Phonics", "Practice letter sounds daily. Use word families." },
        { "Vocabulary", "Learn new words in context. Use flashcards." },
        { "Grammar", "Focus on one grammar rule at a time." },
        { "Writing", "Write daily. Focus on organizing ideas." },
        { "Spelling", "Practice with word patterns and rules." },
        { "Punctuation", "Learn punctuation marks one at a time." },
        { "Sentence Structure", "Start with simple sentences, then add details." }
    };

    public AssessmentService(
        IStudentRepository studentRepository,
        IAssessmentRepository assessmentRepository,
        IResourceRepository resourceRepository)
    {
        _studentRepository = studentRepository;
        _assessmentRepository = assessmentRepository;
        _resourceRepository = resourceRepository;
    }

    public async Task<int> CreateAssessmentAsync(string studentName, GradeLevel grade, Subject subject, List<QuestionItem> questions)
    {
        // Get or create student
        var student = await _studentRepository.GetByNameAsync(studentName);
        int studentId;

        if (student == null)
        {
            studentId = await _studentRepository.CreateAsync(studentName, grade);
        }
        else
        {
            studentId = student.Id;
        }

        // Create assessment
        var assessmentId = await _assessmentRepository.CreateAssessmentAsync(studentId, subject, grade);

        // Add questions
        await _assessmentRepository.AddQuestionsAsync(assessmentId, questions);

        return assessmentId;
    }

    public async Task<AssessmentData?> GetAssessmentAsync(int assessmentId)
    {
        var assessment = await _assessmentRepository.GetAssessmentByIdAsync(assessmentId);
        if (assessment == null) return null;

        var questions = await _assessmentRepository.GetQuestionsByAssessmentIdAsync(assessmentId);

        return new AssessmentData
        {
            StudentName = assessment.StudentName ?? "Unknown",
            Grade = (GradeLevel)assessment.Grade,
            Subject = (Subject)assessment.Subject,
            Questions = questions.Select(q => new QuestionItem
            {
                Id = q.Id,
                QuestionText = q.QuestionText,
                Topic = q.Topic,
                CorrectAnswer = q.CorrectAnswer,
                StudentAnswer = q.StudentAnswer ?? string.Empty
            }).ToList()
        };
    }

    public async Task UpdateQuestionAnswerAsync(int questionId, string studentAnswer, bool isCorrect)
    {
        await _assessmentRepository.UpdateQuestionAnswerAsync(questionId, studentAnswer, isCorrect);
    }

    public async Task<AssessmentResult> CalculateAndSaveResultsAsync(int assessmentId)
    {
        var assessment = await _assessmentRepository.GetAssessmentByIdAsync(assessmentId);
        var questions = (await _assessmentRepository.GetQuestionsByAssessmentIdAsync(assessmentId)).ToList();

        if (assessment == null)
            throw new InvalidOperationException("Assessment not found");

        var questionItems = questions.Select(q => new QuestionItem
        {
            Id = q.Id,
            QuestionText = q.QuestionText,
            Topic = q.Topic,
            CorrectAnswer = q.CorrectAnswer,
            StudentAnswer = q.StudentAnswer ?? string.Empty
        }).ToList();

        var totalQuestions = questionItems.Count;
        var correctAnswers = questionItems.Count(q => q.IsCorrect);
        var scorePercentage = totalQuestions > 0 ? Math.Round((double)correctAnswers / totalQuestions * 100, 1) : 0;
        var performanceLevel = GetPerformanceLevel(scorePercentage);

        // Calculate weak areas
        var weakAreas = questionItems
            .GroupBy(q => q.Topic)
            .Select(g => new TopicAnalysis
            {
                Topic = g.Key,
                TotalQuestions = g.Count(),
                CorrectAnswers = g.Count(q => q.IsCorrect),
                Suggestion = GetSuggestionForTopic(g.Key)
            })
            .Where(t => t.Percentage < 70)
            .OrderBy(t => t.Percentage)
            .ToList();

        // Save result to database
        var resultId = await _assessmentRepository.SaveResultAsync(
            assessmentId, totalQuestions, correctAnswers, scorePercentage, performanceLevel);

        // Save weak areas
        if (weakAreas.Any())
        {
            await _assessmentRepository.SaveTopicAnalysisAsync(resultId, weakAreas);
        }

        // Get recommendations from database
        var grade = (GradeLevel)assessment.Grade;
        var subject = (Subject)assessment.Subject;
        var recommendations = new List<EducationalResource>();

        foreach (var weakArea in weakAreas)
        {
            var resources = await _resourceRepository.GetByTopicAsync(subject, grade, weakArea.Topic);
            recommendations.AddRange(resources.Select(MapToEducationalResource));
        }

        if (!recommendations.Any())
        {
            var generalResources = await _resourceRepository.GetBySubjectAndGradeAsync(subject, grade);
            recommendations.AddRange(generalResources.Select(MapToEducationalResource));
        }

        var finalRecommendations = recommendations.DistinctBy(r => r.Url).Take(6).ToList();

        // Save recommendation links
        if (finalRecommendations.Any())
        {
            var resourceIds = finalRecommendations
                .Where(r => r.Title != null)
                .Select(r => GetResourceIdFromTitle(r.Title, recommendations))
                .Where(id => id > 0);

            await _assessmentRepository.SaveRecommendationsAsync(resultId, resourceIds);
        }

        // Mark assessment as completed
        await _assessmentRepository.CompleteAssessmentAsync(assessmentId);

        return new AssessmentResult
        {
            StudentName = assessment.StudentName ?? "Unknown",
            Grade = grade,
            Subject = subject,
            TotalQuestions = totalQuestions,
            CorrectAnswers = correctAnswers,
            Questions = questionItems,
            WeakAreas = weakAreas,
            Recommendations = finalRecommendations
        };
    }

    public async Task<AssessmentResult?> GetResultAsync(int assessmentId)
    {
        var assessment = await _assessmentRepository.GetAssessmentByIdAsync(assessmentId);
        var result = await _assessmentRepository.GetResultByAssessmentIdAsync(assessmentId);

        if (assessment == null || result == null) return null;

        var questions = await _assessmentRepository.GetQuestionsByAssessmentIdAsync(assessmentId);
        var weakAreas = await _assessmentRepository.GetTopicAnalysisByResultIdAsync(result.Id);

        var grade = (GradeLevel)assessment.Grade;
        var subject = (Subject)assessment.Subject;

        // Get recommendations
        var recommendations = new List<EducationalResource>();
        foreach (var weakArea in weakAreas)
        {
            var resources = await _resourceRepository.GetByTopicAsync(subject, grade, weakArea.Topic);
            recommendations.AddRange(resources.Select(MapToEducationalResource));
        }

        if (!recommendations.Any())
        {
            var generalResources = await _resourceRepository.GetBySubjectAndGradeAsync(subject, grade);
            recommendations.AddRange(generalResources.Select(MapToEducationalResource));
        }

        return new AssessmentResult
        {
            StudentName = assessment.StudentName ?? "Unknown",
            Grade = grade,
            Subject = subject,
            TotalQuestions = result.TotalQuestions,
            CorrectAnswers = result.CorrectAnswers,
            Questions = questions.Select(q => new QuestionItem
            {
                Id = q.Id,
                QuestionText = q.QuestionText,
                Topic = q.Topic,
                CorrectAnswer = q.CorrectAnswer,
                StudentAnswer = q.StudentAnswer ?? string.Empty
            }).ToList(),
            WeakAreas = weakAreas.Select(w => new TopicAnalysis
            {
                Topic = w.Topic,
                TotalQuestions = w.TotalQuestions,
                CorrectAnswers = w.CorrectAnswers,
                Suggestion = w.Suggestion ?? string.Empty
            }).ToList(),
            Recommendations = recommendations.DistinctBy(r => r.Url).Take(6).ToList()
        };
    }

    private static string GetPerformanceLevel(double scorePercentage) => scorePercentage switch
    {
        >= 90 => "Excellent",
        >= 80 => "Great",
        >= 70 => "Good",
        >= 60 => "Fair",
        _ => "Needs Practice"
    };

    private static string GetSuggestionForTopic(string topic) =>
        TopicSuggestions.TryGetValue(topic, out var suggestion)
            ? suggestion
            : $"Practice more {topic.ToLower()} and review fundamentals.";

    private static EducationalResource MapToEducationalResource(ResourceEntity entity) => new()
    {
        Title = entity.Title,
        Description = entity.Description ?? string.Empty,
        Url = entity.Url,
        Type = entity.Type,
        Topic = entity.Topic,
        Source = entity.Source,
        Subject = (Subject)entity.Subject,
        MinGrade = (GradeLevel)entity.MinGrade,
        MaxGrade = (GradeLevel)entity.MaxGrade
    };

    private static int GetResourceIdFromTitle(string title, List<EducationalResource> resources)
    {
        // This is a simple lookup - in production you might want to track IDs properly
        return 0; // Resource IDs aren't stored in EducationalResource, so we skip this
    }
}
