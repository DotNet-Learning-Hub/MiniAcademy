USE MiniAcademyClass;
GO
SELECT dbo.fn_CalculateFinalPrice(5000000,20) AS Expected4000000;
SELECT * FROM dbo.fn_GetStudentCourses(1);
EXEC dbo.usp_GetStudentProfile 1;
DECLARE @n int;
EXEC dbo.usp_GetStudentCount 1,@n OUTPUT;
SELECT @n AS Taken;
-- Expected failures on fresh data. Run without an outer transaction.
EXEC dbo.usp_EnrollStudent 1,1,0;
EXEC dbo.usp_EnrollStudent 3,1,0;
EXEC dbo.usp_EnrollStudent 4,2,0;
-- Run separately for a successful, persistent enrollment:
-- EXEC dbo.usp_EnrollStudent 4,1,20;
