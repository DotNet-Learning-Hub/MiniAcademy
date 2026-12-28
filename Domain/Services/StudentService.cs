using MiniAcademy.Common;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.Contracts.Services;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Domain.Services;

public class StudentService(IStudentRepository repo) : IStudentService
{
    public Result<List<StudentDto>> GetAll(string? city=null, string? code=null, int? course=null, bool unregistered=false)
    {
        return Result<List<StudentDto>>.Success(repo.GetAll(city, code, course, unregistered));
    }

    public Result<StudentDto> GetById(int id)
    {
        var s = repo.GetById(id);
        if (s == null) return Result<StudentDto>.Failure("Student missing.");
        return Result<StudentDto>.Success(new StudentDto(s.Id, s.FullName, s.City, s.IsActive));
    }

    public Result<bool> Deactivate(int id)
    {
        var student = repo.GetById(id);
        if (student == null) return Result<bool>.Failure("Student missing.");
        student.IsActive = false;
        return repo.Update(student)
            ? Result<bool>.Success(true)
            : Result<bool>.Failure("Update failed.");
    }

    public Result<int> Save(Student item)
    {
        if (string.IsNullOrWhiteSpace(item.FullName) || item.FullName.Length > 100)
            return Result<int>.Failure("Invalid name.");
        if (string.IsNullOrWhiteSpace(item.City) || item.City.Length > 50)
            return Result<int>.Failure("Invalid city.");
        if (item.NationalCode.Length != 10 || !item.NationalCode.All(char.IsAsciiDigit))
            return Result<int>.Failure("National code must have ten digits.");
        if (item.BirthDate.Date >= DateTime.Today)
            return Result<int>.Failure("Invalid birth date.");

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