using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentAssessment.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}

public interface IStudyPathDbConnectionFactory : IDbConnectionFactory { }
public interface IStudyPathAIConnectionFactory : IDbConnectionFactory { }

public class StudyPathDbConnectionFactory : IStudyPathDbConnectionFactory
{
    private readonly string _connectionString;

    public StudyPathDbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("StudyPathDB")
            ?? throw new InvalidOperationException("Connection string 'StudyPathDB' not found.");
    }

    public IDbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}

public class StudyPathAIConnectionFactory : IStudyPathAIConnectionFactory
{
    private readonly string _connectionString;

    public StudyPathAIConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("StudyPathAI")
            ?? throw new InvalidOperationException("Connection string 'StudyPathAI' not found.");
    }

    public IDbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}

// Backward compatibility - defaults to StudyPathDB
public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly IStudyPathDbConnectionFactory _studyPathDbFactory;

    public DbConnectionFactory(IStudyPathDbConnectionFactory studyPathDbFactory)
    {
        _studyPathDbFactory = studyPathDbFactory;
    }

    public IDbConnection CreateConnection()
    {
        return _studyPathDbFactory.CreateConnection();
    }
}
