using MiniAcademy.Common;
using MiniAcademy.CustomExceptions;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.Contracts.Services;
using MiniAcademy.Domain.Core.DTOs;

namespace MiniAcademy.Domain.Services;

public class EnrollmentService(IEnrollmentRepository repo,
    IStudentService students, ICourseService courses) : IEnrollmentService
{
    public Result<EnrollmentDetailsDto> GetById(int id)
    {
        if (id <= 0)
            return Result<EnrollmentDetailsDto>.Failure("Invalid enrollment ID.");

        var item = repo.GetById(id);
        if (item == null)
            return Result<EnrollmentDetailsDto>.Failure("Enrollment not found.");

        var dto = new EnrollmentDetailsDto(
            item.Id, item.StudentId, item.CourseId, item.EnrollmentDate,
            item.OriginalPrice, item.DiscountPercent, item.FinalPrice);

        return Result<EnrollmentDetailsDto>.Success(dto);
    }

    private static bool ValidDiscount(decimal value)
        => value >= 0 && value <= 100 && decimal.Round(value, 2) == value;

    public Result<decimal> Quote(int courseId, decimal discount)
    {
        if (!ValidDiscount(discount)) return Result<decimal>.Failure("Invalid discount.");
        var price = courses.ActivePrice(courseId);
        if (!price.IsSuccess) return Result<decimal>.Failure(price.Message!);
        return Result<decimal>.Success(repo.Quote(price.Data, discount));
    }

    public Result<Receipt> Enroll(int studentId, int courseId, decimal discount)
    {
        if (!ValidDiscount(discount)) return Result<Receipt>.Failure("Invalid discount.");
        var student = students.GetById(studentId);
        if (student.Data?.IsActive != true)
            return Result<Receipt>.Failure("Student missing or inactive.");
        var price = courses.ActivePrice(courseId);
        if (!price.IsSuccess) return Result<Receipt>.Failure(price.Message!);

        try
        {
            var receipt = repo.Enroll(studentId, courseId, discount);
            return Result<Receipt>.Success(receipt);
        }
        catch (EnrollmentException ex)
        {
            return Result<Receipt>.Failure(ex.Message);
        }
    }

    public Result<Profile> Profile(int id)
    {
        var profile = repo.Profile(id);
        if (profile == null) return Result<Profile>.Failure("Student missing.");
        return Result<Profile>.Success(profile);
    }

    public Result<int> Count(int id)
    {
        if (!courses.Exists(id).Data) return Result<int>.Failure("Course missing.");
        return Result<int>.Success(repo.Count(id));
    }
}