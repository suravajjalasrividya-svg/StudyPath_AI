using StudentAssessment.Models;

namespace StudentAssessment.Data.Repositories;

public interface IStudentRepository
{
    Task<int> CreateAsync(string name, GradeLevel grade);
    Task<StudentEntity?> GetByIdAsync(int id);
    Task<StudentEntity?> GetByNameAsync(string name);
    Task<IEnumerable<StudentEntity>> GetAllAsync();
}

public class StudentEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Grade { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
