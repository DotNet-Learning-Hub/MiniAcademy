using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Domain.Core.Contracts.Repositories;

public interface IStudentRepository
{
    Student? GetById(int id);
    List<StudentDto> GetAll(string? city, string? code, int? course, bool unregistered);
    int Add(Student item);
    bool Update(Student item);
    bool Delete(int id);
}