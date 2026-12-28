using Dapper;
using Microsoft.Data.SqlClient;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Infrastructure.Repositories;

public class StudentRepository(string connectionString) : IStudentRepository
{
    public Student? GetById(int id)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = "SELECT * FROM dbo.Students WHERE Id=@Id";
        return cn.QuerySingleOrDefault<Student>(sql, new { Id = id });
    }

    public List<StudentDto> GetAll(string? city, string? code, int? course, bool unregistered)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = """
                           SELECT s.Id AS StudentId, FullName, City, IsActive FROM dbo.Students s
                           WHERE (@City IS NULL OR City=@City)
                             AND (@Code IS NULL OR NationalCode=@Code)
                             AND (@Course IS NULL OR EXISTS(
                               SELECT 1 FROM dbo.Enrollments e
                               WHERE e.StudentId=s.Id AND CourseId=@Course))
                             AND (@Unregistered=0 OR NOT EXISTS(
                               SELECT 1 FROM dbo.Enrollments e WHERE e.StudentId=s.Id))
                           ORDER BY StudentId
                           """;
        return cn.Query<StudentDto>(sql, new { City=city, Code=code, Course=course, Unregistered=unregistered }).ToList();
    }

    public int Add(Student item)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = """
                           INSERT dbo.Students (FullName, NationalCode, City, BirthDate, IsActive)
                           OUTPUT INSERTED.Id
                           VALUES (@FullName, @NationalCode, @City, @BirthDate, @IsActive)
                           """;
        return cn.ExecuteScalar<int>(sql, item);
    }

    public bool Update(Student item)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = """
                           UPDATE dbo.Students
                           SET FullName=@FullName, NationalCode=@NationalCode,
                               City=@City, BirthDate=@BirthDate, IsActive=@IsActive
                           WHERE Id=@Id
                           """;
        return cn.Execute(sql, item) == 1;
    }

    public bool Delete(int id)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = "DELETE FROM dbo.Students WHERE Id=@Id";
        return cn.Execute(sql, new { Id = id }) == 1;
    }
}