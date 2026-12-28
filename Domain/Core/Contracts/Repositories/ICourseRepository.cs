using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Domain.Core.Contracts.Repositories;

public interface ICourseRepository
{
    Course? GetById(int id);
    List<CourseDto> GetAll(decimal min, decimal max, bool available);
    int Add(Course item);
    bool Update(Course item);
    bool Delete(int id);
}