using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using MiniAcademy.CustomExceptions;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Infrastructure.Repositories;

public class EnrollmentRepository(string connectionString) : IEnrollmentRepository
{
    public Enrollment? GetById(int id)
    {
        using var cn = new SqlConnection(connectionString);
        const string sql = """
                           SELECT EnrollmentId AS Id, StudentId, CourseId,
                                  EnrollmentDate, OriginalPrice, DiscountPercent, FinalPrice
                           FROM dbo.Enrollments
                           WHERE EnrollmentId = @Id
                           """;
        return cn.QuerySingleOrDefault<Enrollment>(sql, new { Id = id });
    }

    public decimal Quote(decimal price, decimal discount)
    {
        using var cn = new SqlConnection(connectionString);
        return cn.ExecuteScalar<decimal>(
            "SELECT dbo.fn_CalculateFinalPrice(@Price,@Discount)", new { Price=price, Discount=discount });
    }

    public Receipt Enroll(int studentId, int courseId, decimal discount)
    {
        using var cn = new SqlConnection(connectionString);
        var receipt = cn.QuerySingle<Receipt>("dbo.usp_EnrollStudent",
            new { StudentId=studentId, CourseId=courseId, Discount=discount }, commandType: CommandType.StoredProcedure);
        if (receipt.Error != null) throw new EnrollmentException(receipt.Error);
        return receipt;
    }

    public Profile? Profile(int studentId)
    {
        using var cn = new SqlConnection(connectionString);
        using var rows = cn.QueryMultiple("dbo.usp_GetStudentProfile",
            new { StudentId=studentId }, commandType: CommandType.StoredProcedure);
        var student = rows.ReadSingleOrDefault<StudentDto>();
        var courses = rows.Read<HistoryDto>().ToList();
        return student == null ? null : new Profile(student, courses);
    }

    public int Count(int courseId)
    {
        using var cn = new SqlConnection(connectionString);
        var p = new DynamicParameters();
        p.Add("CourseId", courseId);
        p.Add("Total", dbType: DbType.Int32, direction: ParameterDirection.Output);
        cn.Execute("dbo.usp_GetStudentCount", p, commandType: CommandType.StoredProcedure);
        return p.Get<int>("Total");
    }
}