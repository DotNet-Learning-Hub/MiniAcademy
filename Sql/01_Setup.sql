USE master;
GO
IF DB_ID('MiniAcademyClass') IS NULL CREATE DATABASE MiniAcademyClass;
GO
USE MiniAcademyClass;
GO
SET XACT_ABORT ON;
BEGIN TRAN;
IF OBJECT_ID('dbo.Students') IS NULL
BEGIN
 CREATE TABLE dbo.Students(
   Id int IDENTITY PRIMARY KEY,
   FullName nvarchar(100) NOT NULL,
   NationalCode char(10) NOT NULL UNIQUE,
   City nvarchar(50) NOT NULL,
   BirthDate date NOT NULL,
   IsActive bit NOT NULL
 );
 CREATE TABLE dbo.Teachers(
   Id int IDENTITY PRIMARY KEY,
   FullName nvarchar(100) NOT NULL,
   Specialty nvarchar(100) NOT NULL,
   IsActive bit NOT NULL
 );
 CREATE TABLE dbo.Courses(
   Id int IDENTITY PRIMARY KEY,
   Title nvarchar(100) NOT NULL,
   TeacherId int NOT NULL REFERENCES dbo.Teachers,
   Price decimal(18,2) NOT NULL CHECK(Price>=0),
   Capacity int NOT NULL CHECK(Capacity>0),
   IsActive bit NOT NULL
 );
 CREATE TABLE dbo.Enrollments(
   EnrollmentId int IDENTITY PRIMARY KEY,
   StudentId int NOT NULL REFERENCES dbo.Students,
   CourseId int NOT NULL REFERENCES dbo.Courses,
   EnrollmentDate datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
   OriginalPrice decimal(18,2) NOT NULL,
   DiscountPercent decimal(5,2) NOT NULL CHECK(DiscountPercent BETWEEN 0 AND 100),
   FinalPrice decimal(18,2) NOT NULL,
   UNIQUE(CourseId,StudentId)
 );
 CREATE TABLE dbo.Accounts(
   AccountId int IDENTITY PRIMARY KEY,
   Username nvarchar(50) NOT NULL UNIQUE,
   PasswordHash varchar(200) NOT NULL
 );
 INSERT dbo.Teachers VALUES (N'Ali',N'Backend',1),(N'Sara',N'Data',1);
 INSERT dbo.Students VALUES
 (N'Mina','0012345678',N'Tehran','20010402',1),
 (N'Reza','0000000002',N'Shiraz','19990401',1),
 (N'Parsa','0000000003',N'Tehran','20000620',0),
 (N'Zahra','0000000004',N'Tehran','20020403',1);
 INSERT dbo.Courses VALUES
 (N'C#',1,5000000,2,1),(N'SQL Server',2,3000000,1,1),
 (N'ASP.NET Core',1,8000000,8,1),(N'Legacy',1,100,2,0);
 INSERT dbo.Enrollments(StudentId,CourseId,OriginalPrice,DiscountPercent,FinalPrice)
 VALUES(1,1,5000000,0,5000000),(2,2,3000000,10,2700000);
END;
COMMIT;
GO
