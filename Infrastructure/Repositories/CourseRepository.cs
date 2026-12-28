using Dapper;
using Microsoft.Data.SqlClient;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Infrastructure.Repositories;

public class CourseRepository(string connectionString) : ICourseRepository
{
    public Course? GetById(int id)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = "SELECT * FROM dbo.Courses WHERE Id=@Id";
        return cn.QuerySingleOrDefault<Course>(sql, new { Id = id });
    }

    public List<CourseDto> GetAll(decimal min, decimal max, bool available)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = """
                           SELECT c.Id AS CourseId,c.Title,t.FullName AS TeacherName,c.Price,c.Capacity,
                               COUNT(e.EnrollmentId) AS Taken,
                               c.Capacity-COUNT(e.EnrollmentId) AS Remaining,
                               COALESCE(SUM(e.FinalPrice),0) AS Revenue,c.IsActive
                           FROM dbo.Courses c JOIN dbo.Teachers t ON t.Id=c.TeacherId
                           LEFT JOIN dbo.Enrollments e ON c.Id=e.CourseId
                           WHERE c.Price BETWEEN @Min AND @Max
                           GROUP BY c.Id,c.Title,t.FullName,c.Price,c.Capacity,c.IsActive
                           HAVING @Available=0 OR (c.IsActive=1 AND COUNT(e.EnrollmentId)<c.Capacity)
                           ORDER BY Taken DESC,c.Id
                           """;
        return cn.Query<CourseDto>(sql, new { Min=min, Max=max, Available=available }).ToList();
    }

    public int Add(Course item)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = """
                           INSERT dbo.Courses (Title, TeacherId, Price, Capacity, IsActive)
                           OUTPUT INSERTED.Id
                           VALUES (@Title, @TeacherId, @Price, @Capacity, @IsActive)
                           """;
        return cn.ExecuteScalar<int>(sql, item);
    }

    public bool Update(Course item)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = """
                           UPDATE dbo.Courses
                           SET Title=@Title, TeacherId=@TeacherId,
                               Price=@Price, Capacity=@Capacity, IsActive=@IsActive
                           WHERE Id=@Id
                           """;
        return cn.Execute(sql, item) == 1;
    }

    public bool Delete(int id)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = "DELETE FROM dbo.Courses WHERE Id=@Id";
        return cn.Execute(sql, new { Id = id }) == 1;
    }
}