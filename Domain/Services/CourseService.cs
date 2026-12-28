using MiniAcademy.Common;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.Contracts.Services;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Domain.Services;

public class CourseService(ICourseRepository repo, ITeacherService teachers) : ICourseService
{
    public Result<List<CourseDto>> GetAll(decimal min=0, decimal max=9999999999999999.99m, bool available=false)
    {
        if (min < 0 || max < min)
            return Result<List<CourseDto>>.Failure("Invalid range.");
        return Result<List<CourseDto>>.Success(repo.GetAll(min, max, available));
    }

    public Result<decimal> ActivePrice(int id)
    {
        var course = repo.GetById(id);
        if (course == null || !course.IsActive)
            return Result<decimal>.Failure("Course missing or inactive.");
        return Result<decimal>.Success(course.Price);
    }

    public Result<bool> Exists(int id) => Result<bool>.Success(repo.GetById(id) != null);

    public Result<int> Save(Course item)
    {
        if (string.IsNullOrWhiteSpace(item.Title) || item.Title.Length > 100)
            return Result<int>.Failure("Invalid title.");
        if (item.Price < 0 || item.Price > 9999999999999999.99m ||
            decimal.Round(item.Price, 2) != item.Price || item.Capacity < 1)
            return Result<int>.Failure("Check price and capacity.");
        if (!teachers.IsActive(item.TeacherId).Data)
            return Result<int>.Failure("Select an active teacher.");
        if (item.Id != 0)
        {
            var old = repo.GetById(item.Id);
            if (old == null || item.Capacity < old.Capacity)
                return Result<int>.Failure("Course missing or capacity decreased.");
        }

        if (item.Id == 0) return Result<int>.Success(repo.Add(item));
        if (!repo.Update(item)) return Result<int>.Failure("Record missing.");
        return Result<int>.Success(item.Id);
    }

    public Result<bool> Delete(int id)
    {
        if (!repo.Delete(id)) return Result<bool>.Failure("Record missing.");
        return Result<bool>.Success(true);
    }
}