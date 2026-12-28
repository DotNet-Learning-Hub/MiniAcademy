USE MiniAcademyClass;
GO
CREATE OR ALTER FUNCTION dbo.fn_CalculateFinalPrice
(@Price decimal(18,2), @Discount decimal(5,2))
RETURNS decimal(18,2)
AS
BEGIN
 RETURN CASE WHEN @Price>=0 AND @Discount BETWEEN 0 AND 100
   THEN ROUND(@Price*(100-@Discount)/100,2) END;
END;
GO
CREATE OR ALTER FUNCTION dbo.fn_GetStudentCourses(@StudentId int)
RETURNS TABLE AS RETURN
(
 SELECT c.Title,t.FullName AS TeacherName,e.OriginalPrice,
        e.DiscountPercent,e.FinalPrice,e.EnrollmentDate
 FROM dbo.Enrollments e
 JOIN dbo.Courses c ON c.Id=e.CourseId
 JOIN dbo.Teachers t ON t.Id=c.TeacherId
 WHERE e.StudentId=@StudentId
);
GO
