-- QuestionBank Table for StudyPath AI
-- Run this script in SQL Server Management Studio

USE StudyPathDB;
GO

-- Drop if exists
IF OBJECT_ID('dbo.QuestionBank', 'U') IS NOT NULL DROP TABLE dbo.QuestionBank;
GO

-- QuestionBank Table - stores pre-defined questions for assessments
CREATE TABLE dbo.QuestionBank (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    QuestionText NVARCHAR(500) NOT NULL,
    CorrectAnswer NVARCHAR(200) NOT NULL,
    Topic NVARCHAR(100) NOT NULL,
    Subject INT NOT NULL CHECK (Subject IN (0, 1)), -- 0=Math, 1=ELA
    Grade INT NOT NULL CHECK (Grade >= 0 AND Grade <= 5), -- 0=Kindergarten, 1-5=Grades
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);
GO

-- Create indexes
CREATE INDEX IX_QuestionBank_Subject_Grade ON dbo.QuestionBank(Subject, Grade);
CREATE INDEX IX_QuestionBank_Topic ON dbo.QuestionBank(Topic);
GO

-- Insert sample Math questions
INSERT INTO dbo.QuestionBank (QuestionText, CorrectAnswer, Topic, Subject, Grade)
VALUES
    -- Kindergarten Math (Grade 0)
    ('What is 1 + 1?', '2', 'Addition', 0, 0),
    ('What is 2 + 1?', '3', 'Addition', 0, 0),
    ('What is 3 - 1?', '2', 'Subtraction', 0, 0),
    ('Count the apples: 🍎🍎🍎', '3', 'Counting', 0, 0),

    -- Grade 1 Math
    ('What is 5 + 3?', '8', 'Addition', 0, 1),
    ('What is 9 - 4?', '5', 'Subtraction', 0, 1),
    ('What is 7 + 6?', '13', 'Addition', 0, 1),
    ('What is 10 - 3?', '7', 'Subtraction', 0, 1),

    -- Grade 2 Math
    ('What is 12 + 15?', '27', 'Addition', 0, 2),
    ('What is 25 - 13?', '12', 'Subtraction', 0, 2),
    ('What is 3 x 4?', '12', 'Multiplication', 0, 2),
    ('What is 2 x 5?', '10', 'Multiplication', 0, 2),

    -- Grade 3 Math
    ('What is 45 + 38?', '83', 'Addition', 0, 3),
    ('What is 6 x 7?', '42', 'Multiplication', 0, 3),
    ('What is 24 / 4?', '6', 'Division', 0, 3),
    ('What is 8 x 9?', '72', 'Multiplication', 0, 3),

    -- Grade 4 Math
    ('What is 1/2 + 1/4?', '3/4', 'Fractions', 0, 4),
    ('What is 125 x 4?', '500', 'Multiplication', 0, 4),
    ('What is 144 / 12?', '12', 'Division', 0, 4),
    ('What is 3/4 - 1/4?', '2/4 or 1/2', 'Fractions', 0, 4),

    -- Grade 5 Math
    ('What is 0.5 + 0.25?', '0.75', 'Decimals', 0, 5),
    ('What is 15% of 200?', '30', 'Percentages', 0, 5),
    ('What is the area of a rectangle with length 8 and width 5?', '40', 'Geometry', 0, 5),
    ('What is 2/3 x 3/4?', '6/12 or 1/2', 'Fractions', 0, 5);
GO

-- Insert sample ELA questions
INSERT INTO dbo.QuestionBank (QuestionText, CorrectAnswer, Topic, Subject, Grade)
VALUES
    -- Kindergarten ELA (Grade 0)
    ('What letter does "Apple" start with?', 'A', 'Phonics', 1, 0),
    ('What sound does the letter B make?', 'buh', 'Phonics', 1, 0),
    ('Which word rhymes with "cat"?', 'bat, hat, mat', 'Phonics', 1, 0),

    -- Grade 1 ELA
    ('What is the opposite of "big"?', 'small', 'Vocabulary', 1, 1),
    ('Complete: The dog ___ (run/runs) fast.', 'runs', 'Grammar', 1, 1),
    ('What punctuation ends a question?', '?', 'Punctuation', 1, 1),

    -- Grade 2 ELA
    ('What is a noun?', 'A person, place, or thing', 'Grammar', 1, 2),
    ('Spell the word for the number 8.', 'eight', 'Spelling', 1, 2),
    ('What is the plural of "child"?', 'children', 'Grammar', 1, 2),

    -- Grade 3 ELA
    ('What is an adjective?', 'A word that describes a noun', 'Grammar', 1, 3),
    ('What does "enormous" mean?', 'Very big or huge', 'Vocabulary', 1, 3),
    ('What is the past tense of "go"?', 'went', 'Grammar', 1, 3),

    -- Grade 4 ELA
    ('What is a simile?', 'A comparison using like or as', 'Writing', 1, 4),
    ('What is the main idea of a paragraph?', 'The central point or message', 'Reading Comprehension', 1, 4),
    ('Identify the verb: "She quickly ran home."', 'ran', 'Grammar', 1, 4),

    -- Grade 5 ELA
    ('What is a metaphor?', 'A direct comparison without using like or as', 'Writing', 1, 5),
    ('What does "infer" mean?', 'To conclude from evidence', 'Reading Comprehension', 1, 5),
    ('What is the difference between "their", "there", and "they''re"?', 'their=possessive, there=place, they''re=they are', 'Grammar', 1, 5);
GO

PRINT 'QuestionBank table created and populated successfully!';
GO
