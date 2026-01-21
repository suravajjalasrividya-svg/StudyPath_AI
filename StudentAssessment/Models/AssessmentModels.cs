namespace StudentAssessment.Models;

public enum Subject { Math, ELA }

public enum GradeLevel
{
    Kindergarten = 0, Grade1 = 1, Grade2 = 2, Grade3 = 3, Grade4 = 4, Grade5 = 5
}

public class QuestionItem
{
    public int Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public string StudentAnswer { get; set; } = string.Empty;
    public bool IsCorrect => !string.IsNullOrWhiteSpace(StudentAnswer) && CompareAnswers(StudentAnswer, CorrectAnswer);

    private static bool CompareAnswers(string studentAnswer, string correctAnswer)
    {
        var student = studentAnswer.Trim().ToLowerInvariant();
        var correct = correctAnswer.Trim().ToLowerInvariant();

        // Direct match
        if (student.Equals(correct, StringComparison.OrdinalIgnoreCase))
            return true;

        // Handle multiple acceptable answers (separated by " or ")
        var acceptableAnswers = correct.Split(new[] { " or " }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var acceptable in acceptableAnswers)
        {
            if (student.Equals(acceptable.Trim(), StringComparison.OrdinalIgnoreCase))
                return true;
            if (CompareNumericValues(student, acceptable.Trim()))
                return true;
        }

        // Compare as numeric values
        return CompareNumericValues(student, correct);
    }

    private static bool CompareNumericValues(string a, string b)
    {
        // Try parsing as decimals (handles ".75" vs "0.75")
        if (TryParseDecimal(a, out var decA) && TryParseDecimal(b, out var decB))
            return Math.Abs(decA - decB) < 0.0001m;

        // Try parsing as fractions (handles "1/2" vs "0.5")
        if (TryParseFraction(a, out var fracA) && TryParseFraction(b, out var fracB))
            return Math.Abs(fracA - fracB) < 0.0001m;

        // Cross-compare: fraction vs decimal
        if (TryParseFraction(a, out fracA) && TryParseDecimal(b, out decB))
            return Math.Abs(fracA - decB) < 0.0001m;
        if (TryParseDecimal(a, out decA) && TryParseFraction(b, out fracB))
            return Math.Abs(decA - fracB) < 0.0001m;

        return false;
    }

    private static bool TryParseDecimal(string value, out decimal result)
    {
        value = value.Trim();
        // Handle values like ".75" by adding leading zero
        if (value.StartsWith("."))
            value = "0" + value;
        return decimal.TryParse(value, out result);
    }

    private static bool TryParseFraction(string value, out decimal result)
    {
        result = 0;
        value = value.Trim();
        var parts = value.Split('/');
        if (parts.Length != 2)
            return false;
        if (decimal.TryParse(parts[0].Trim(), out var numerator) &&
            decimal.TryParse(parts[1].Trim(), out var denominator) &&
            denominator != 0)
        {
            result = numerator / denominator;
            return true;
        }
        return false;
    }
}

public class AssessmentData
{
    public string StudentName { get; set; } = string.Empty;
    public GradeLevel Grade { get; set; } = GradeLevel.Grade1;
    public Subject Subject { get; set; } = Subject.Math;
    public List<QuestionItem> Questions { get; set; } = new() { new QuestionItem { Id = 1 } };
}

public class AssessmentResult
{
    public string StudentName { get; set; } = string.Empty;
    public GradeLevel Grade { get; set; }
    public Subject Subject { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public double ScorePercentage => TotalQuestions > 0 ? Math.Round((double)CorrectAnswers / TotalQuestions * 100, 1) : 0;
    public string PerformanceLevel => ScorePercentage switch
    {
        >= 90 => "Excellent", >= 80 => "Great", >= 70 => "Good", >= 60 => "Fair", _ => "Needs Practice"
    };
    public List<QuestionItem> Questions { get; set; } = new();
    public List<TopicAnalysis> WeakAreas { get; set; } = new();
    public List<EducationalResource> Recommendations { get; set; } = new();
}

public class TopicAnalysis
{
    public string Topic { get; set; } = string.Empty;
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public double Percentage => TotalQuestions > 0 ? Math.Round((double)CorrectAnswers / TotalQuestions * 100, 1) : 0;
    public string Suggestion { get; set; } = string.Empty;
}

public class EducationalResource
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public Subject Subject { get; set; }
    public GradeLevel MinGrade { get; set; }
    public GradeLevel MaxGrade { get; set; }
}

// Entity for QuestionBank table
public class QuestionBankEntity
{
    public int Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public int Subject { get; set; }
    public int Grade { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
