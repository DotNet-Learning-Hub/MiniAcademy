USE MiniAcademyClass;
GO
CREATE OR ALTER PROCEDURE dbo.usp_EnrollStudent
 @StudentId int, @CourseId int, @Discount decimal(5,2)
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 BEGIN TRY
  BEGIN TRAN;
  DECLARE @Price decimal(18,2), @Seats int, @Error nvarchar(120);
  SELECT @Price=Price,@Seats=Capacity FROM dbo.Courses WITH(UPDLOCK,HOLDLOCK)
  WHERE Id=@CourseId AND IsActive=1;

  IF @Price IS NULL SET @Error=N'Course missing or inactive.';
  ELSE IF @Discount IS NULL OR @Discount NOT BETWEEN 0 AND 100
    SET @Error=N'Invalid discount.';
  ELSE IF NOT EXISTS(SELECT 1 FROM dbo.Students WITH(HOLDLOCK)
                     WHERE Id=@StudentId AND IsActive=1)
    SET @Error=N'Student missing or inactive.';
  ELSE IF EXISTS(SELECT 1 FROM dbo.Enrollments
                 WHERE CourseId=@CourseId AND StudentId=@StudentId)
    SET @Error=N'Already enrolled.';
  ELSE IF (SELECT COUNT(*) FROM dbo.Enrollments WHERE CourseId=@CourseId)>=@Seats
    SET @Error=N'Course full.';

  IF @Error IS NOT NULL
  BEGIN
   ROLLBACK;
   SELECT 0 AS EnrollmentId,CAST(0 AS decimal(18,2)) AS FinalPrice,@Error AS Error;
   RETURN;
  END;

  DECLARE @Final decimal(18,2)=dbo.fn_CalculateFinalPrice(@Price,@Discount);
  INSERT dbo.Enrollments(StudentId,CourseId,OriginalPrice,DiscountPercent,FinalPrice)
  VALUES(@StudentId,@CourseId,@Price,@Discount,@Final);
  DECLARE @Id int=CONVERT(int,SCOPE_IDENTITY());
  COMMIT;
  SELECT @Id AS EnrollmentId,@Final AS FinalPrice,CAST(NULL AS nvarchar(120)) AS Error;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK;
  THROW;
 END CATCH;
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_GetStudentProfile @StudentId int
AS
BEGIN
 SET NOCOUNT ON;
 SELECT Id AS StudentId,FullName,City,IsActive FROM dbo.Students WHERE Id=@StudentId;
 SELECT * FROM dbo.fn_GetStudentCourses(@StudentId) ORDER BY EnrollmentDate;
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_GetStudentCount @CourseId int,@Total int OUTPUT
AS
 SELECT @Total=COUNT(*) FROM dbo.Enrollments WHERE CourseId=@CourseId;
GO
