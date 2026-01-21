using StudentAssessment.Models;

namespace StudentAssessment.Data.Repositories;

public interface IResourceRepository
{
    Task<IEnumerable<ResourceEntity>> GetAllAsync();
    Task<IEnumerable<ResourceEntity>> GetBySubjectAndGradeAsync(Subject subject, GradeLevel grade);
    Task<IEnumerable<ResourceEntity>> GetByTopicAsync(Subject subject, GradeLevel grade, string topic);
    Task<ResourceEntity?> GetByIdAsync(int id);
    Task<int> CreateAsync(EducationalResource resource);
}

public class ResourceEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public int Subject { get; set; }
    public int MinGrade { get; set; }
    public int MaxGrade { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
