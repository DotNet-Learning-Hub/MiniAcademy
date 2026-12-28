using Dapper;
using Microsoft.Data.SqlClient;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Infrastructure.Repositories;

public class TeacherRepository(string connectionString) : ITeacherRepository
{
    public Teacher? GetById(int id)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = "SELECT * FROM dbo.Teachers WHERE Id=@Id";
        return cn.QuerySingleOrDefault<Teacher>(sql, new { Id = id });
    }

    public List<TeacherDto> GetAll(string? name)
    {
        using var cn = new SqlConnection(connectionString);
        return cn.Query<TeacherDto>("""
                                    SELECT Id AS TeacherId,FullName,Specialty,IsActive FROM dbo.Teachers
                                    WHERE @Name IS NULL OR FullName LIKE N'%'+@Name+N'%'
                                    ORDER BY TeacherId
                                    """, new { Name=name }).ToList();
    }

    public int Add(Teacher item)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = """
                           INSERT dbo.Teachers (FullName, Specialty, IsActive)
                           OUTPUT INSERTED.Id
                           VALUES (@FullName, @Specialty, @IsActive)
                           """;
        return cn.ExecuteScalar<int>(sql, item);
    }

    public bool Update(Teacher item)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = """
                           UPDATE dbo.Teachers
                           SET FullName=@FullName, Specialty=@Specialty,
                               IsActive=@IsActive
                           WHERE Id=@Id
                           """;
        return cn.Execute(sql, item) == 1;
    }

    public bool Delete(int id)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = "DELETE FROM dbo.Teachers WHERE Id=@Id";
        return cn.Execute(sql, new { Id = id }) == 1;
    }
}