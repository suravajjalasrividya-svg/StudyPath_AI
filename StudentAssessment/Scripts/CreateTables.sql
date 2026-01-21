-- StudyPath AI Database Schema
-- Creates all required tables for the StudentAssessment application

USE StudyPathDB;
GO

-- Drop existing tables if they exist (in correct order due to FK constraints)
IF OBJECT_ID('dbo.AssessmentQuestions', 'U') IS NOT NULL DROP TABLE dbo.AssessmentQuestions;
IF OBJECT_ID('dbo.TopicAnalysis', 'U') IS NOT NULL DROP TABLE dbo.TopicAnalysis;
IF OBJECT_ID('dbo.AssessmentRecommendations', 'U') IS NOT NULL DROP TABLE dbo.AssessmentRecommendations;
IF OBJECT_ID('dbo.AssessmentResults', 'U') IS NOT NULL DROP TABLE dbo.AssessmentResults;
IF OBJECT_ID('dbo.Assessments', 'U') IS NOT NULL DROP TABLE dbo.Assessments;
IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL DROP TABLE dbo.Students;
IF OBJECT_ID('dbo.EducationalResources', 'U') IS NOT NULL DROP TABLE dbo.EducationalResources;
GO

-- Students Table
CREATE TABLE dbo.Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Grade INT NOT NULL CHECK (Grade >= 0 AND Grade <= 5), -- 0=Kindergarten, 1-5=Grade1-5
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    UpdatedAt DATETIME2 DEFAULT GETDATE()
);
GO

-- Assessments Table
CREATE TABLE dbo.Assessments (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    Subject INT NOT NULL CHECK (Subject IN (0, 1)), -- 0=Math, 1=ELA
    Grade INT NOT NULL CHECK (Grade >= 0 AND Grade <= 5),
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    CompletedAt DATETIME2 NULL,
    CONSTRAINT FK_Assessments_Students FOREIGN KEY (StudentId) REFERENCES dbo.Students(Id)
);
GO

-- Assessment Questions Table
CREATE TABLE dbo.AssessmentQuestions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AssessmentId INT NOT NULL,
    QuestionText NVARCHAR(500) NOT NULL,
    Topic NVARCHAR(100) NOT NULL,
    CorrectAnswer NVARCHAR(200) NOT NULL,
    StudentAnswer NVARCHAR(200) NULL,
    IsCorrect BIT NULL,
    QuestionOrder INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_AssessmentQuestions_Assessments FOREIGN KEY (AssessmentId) REFERENCES dbo.Assessments(Id) ON DELETE CASCADE
);
GO

-- Assessment Results Table
CREATE TABLE dbo.AssessmentResults (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AssessmentId INT NOT NULL UNIQUE,
    TotalQuestions INT NOT NULL,
    CorrectAnswers INT NOT NULL,
    ScorePercentage DECIMAL(5,2) NOT NULL,
    PerformanceLevel NVARCHAR(50) NOT NULL,
    CalculatedAt DATETIME2 DEFAULT GETDATE(),
    CONSTRAINT FK_AssessmentResults_Assessments FOREIGN KEY (AssessmentId) REFERENCES dbo.Assessments(Id) ON DELETE CASCADE
);
GO

-- Topic Analysis Table (Weak Areas)
CREATE TABLE dbo.TopicAnalysis (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AssessmentResultId INT NOT NULL,
    Topic NVARCHAR(100) NOT NULL,
    TotalQuestions INT NOT NULL,
    CorrectAnswers INT NOT NULL,
    Percentage DECIMAL(5,2) NOT NULL,
    Suggestion NVARCHAR(500) NULL,
    CONSTRAINT FK_TopicAnalysis_AssessmentResults FOREIGN KEY (AssessmentResultId) REFERENCES dbo.AssessmentResults(Id) ON DELETE CASCADE
);
GO

-- Educational Resources Table
CREATE TABLE dbo.EducationalResources (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500) NULL,
    Url NVARCHAR(500) NOT NULL,
    Type NVARCHAR(50) NOT NULL, -- Video, Interactive, Practice, Game, Reading, Article
    Topic NVARCHAR(100) NOT NULL,
    Source NVARCHAR(100) NOT NULL, -- Khan Academy, YouTube, IXL, etc.
    Subject INT NOT NULL CHECK (Subject IN (0, 1)), -- 0=Math, 1=ELA
    MinGrade INT NOT NULL CHECK (MinGrade >= 0 AND MinGrade <= 5),
    MaxGrade INT NOT NULL CHECK (MaxGrade >= 0 AND MaxGrade <= 5),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);
GO

-- Assessment Recommendations Junction Table
CREATE TABLE dbo.AssessmentRecommendations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AssessmentResultId INT NOT NULL,
    ResourceId INT NOT NULL,
    CONSTRAINT FK_AssessmentRecommendations_Results FOREIGN KEY (AssessmentResultId) REFERENCES dbo.AssessmentResults(Id) ON DELETE CASCADE,
    CONSTRAINT FK_AssessmentRecommendations_Resources FOREIGN KEY (ResourceId) REFERENCES dbo.EducationalResources(Id),
    CONSTRAINT UQ_AssessmentRecommendations UNIQUE (AssessmentResultId, ResourceId)
);
GO

-- Create indexes for better query performance
CREATE INDEX IX_Assessments_StudentId ON dbo.Assessments(StudentId);
CREATE INDEX IX_Assessments_Subject ON dbo.Assessments(Subject);
CREATE INDEX IX_AssessmentQuestions_AssessmentId ON dbo.AssessmentQuestions(AssessmentId);
CREATE INDEX IX_TopicAnalysis_AssessmentResultId ON dbo.TopicAnalysis(AssessmentResultId);
CREATE INDEX IX_EducationalResources_Subject_Topic ON dbo.EducationalResources(Subject, Topic);
CREATE INDEX IX_EducationalResources_Grade ON dbo.EducationalResources(MinGrade, MaxGrade);
GO

-- Insert sample educational resources
INSERT INTO dbo.EducationalResources (Title, Description, Url, Type, Topic, Source, Subject, MinGrade, MaxGrade)
VALUES
    -- Math Resources
    ('Khan Academy Addition', 'Learn addition basics with interactive lessons', 'https://www.khanacademy.org/math/addition', 'Interactive', 'Addition', 'Khan Academy', 0, 0, 2),
    ('Khan Academy Subtraction', 'Master subtraction with step-by-step lessons', 'https://www.khanacademy.org/math/subtraction', 'Interactive', 'Subtraction', 'Khan Academy', 0, 0, 2),
    ('Khan Academy Multiplication', 'Multiplication facts and strategies', 'https://www.khanacademy.org/math/multiplication', 'Interactive', 'Multiplication', 'Khan Academy', 0, 2, 5),
    ('Khan Academy Division', 'Division concepts and practice', 'https://www.khanacademy.org/math/division', 'Interactive', 'Division', 'Khan Academy', 0, 2, 5),
    ('Khan Academy Fractions', 'Understanding fractions visually', 'https://www.khanacademy.org/math/fractions', 'Interactive', 'Fractions', 'Khan Academy', 0, 2, 5),
    ('IXL Math Practice', 'Personalized math practice', 'https://www.ixl.com/math', 'Practice', 'General Math', 'IXL', 0, 0, 5),
    ('Prodigy Math Game', 'Learn math through gaming', 'https://www.prodigygame.com', 'Game', 'General Math', 'Prodigy', 0, 0, 5),
    ('Math Playground', 'Fun math games and logic puzzles', 'https://www.mathplayground.com', 'Game', 'Word Problems', 'Math Playground', 0, 1, 5),

    -- ELA Resources
    ('Khan Academy Grammar', 'Grammar lessons and exercises', 'https://www.khanacademy.org/humanities/grammar', 'Interactive', 'Grammar', 'Khan Academy', 1, 1, 5),
    ('ReadWorks', 'Reading comprehension passages and questions', 'https://www.readworks.org', 'Reading', 'Reading Comprehension', 'ReadWorks', 1, 0, 5),
    ('Starfall Reading', 'Learn to read with phonics', 'https://www.starfall.com', 'Interactive', 'Phonics', 'Starfall', 1, 0, 2),
    ('SpellingCity', 'Vocabulary and spelling games', 'https://www.spellingcity.com', 'Game', 'Spelling', 'SpellingCity', 1, 0, 5),
    ('Epic! Reading', 'Digital library for kids', 'https://www.getepic.com', 'Reading', 'Reading Comprehension', 'Epic!', 1, 0, 5),
    ('ABCya Vocabulary', 'Vocabulary building games', 'https://www.abcya.com', 'Game', 'Vocabulary', 'ABCya', 1, 0, 3),
    ('Storyline Online', 'Read-aloud videos by actors', 'https://storylineonline.net', 'Video', 'Reading Comprehension', 'Storyline Online', 1, 0, 3);
GO

PRINT 'StudyPathDB tables created successfully!';
GO
