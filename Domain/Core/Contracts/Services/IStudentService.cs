using MiniAcademy.Common;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Domain.Core.Contracts.Services;

public interface IStudentService
{
    Result<List<StudentDto>> GetAll(string? city=null, string? code=null, int? course=null, bool unregistered=false);
    Result<StudentDto> GetById(int id);
    Result<bool> Deactivate(int id);
    Result<int> Save(Student item);
    Result<bool> Delete(int id);
}