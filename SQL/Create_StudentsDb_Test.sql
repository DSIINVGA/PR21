IF DB_ID(N'StudentsDb_Test') IS NULL
BEGIN
    CREATE DATABASE StudentsDb_Test;
END
GO

USE StudentsDb_Test;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        GroupName NVARCHAR(50) NOT NULL,
        AverageGrade FLOAT NOT NULL
    );
END
GO
