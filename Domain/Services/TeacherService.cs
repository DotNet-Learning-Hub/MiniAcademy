using MiniAcademy.Common;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.Contracts.Services;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Domain.Services;

public class TeacherService(ITeacherRepository repo) : ITeacherService
{
    public Result<List<TeacherDto>> GetAll(string? name=null)
    {
        return Result<List<TeacherDto>>.Success(repo.GetAll(name));
    }

    public Result<bool> IsActive(int id)
        => Result<bool>.Success(repo.GetById(id)?.IsActive == true);

    public Result<int> Save(Teacher item)
    {
        if (string.IsNullOrWhiteSpace(item.FullName) || item.FullName.Length > 100)
            return Result<int>.Failure("Invalid name.");
        if (string.IsNullOrWhiteSpace(item.Specialty) || item.Specialty.Length > 100)
            return Result<int>.Failure("Invalid specialty.");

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