using MiniAcademy.Common;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Domain.Core.Contracts.Services;

public interface ITeacherService
{
    Result<List<TeacherDto>> GetAll(string? name=null);
    Result<bool> IsActive(int id);
    Result<int> Save(Teacher item);
    Result<bool> Delete(int id);
}