using StudentAssessment.Models;

namespace StudentAssessment.Data.Repositories;

public interface IQuestionBankRepository
{
    Task<IEnumerable<QuestionBankEntity>> GetBySubjectAndGradeAsync(Subject subject, GradeLevel grade);
    Task<IEnumerable<QuestionBankEntity>> GetAllActiveAsync();
    Task<QuestionBankEntity?> GetByIdAsync(int id);
}
