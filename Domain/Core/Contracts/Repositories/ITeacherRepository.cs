using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Domain.Core.Contracts.Repositories;

public interface ITeacherRepository
{
    Teacher? GetById(int id);
    List<TeacherDto> GetAll(string? name);
    int Add(Teacher item);
    bool Update(Teacher item);
    bool Delete(int id);
}