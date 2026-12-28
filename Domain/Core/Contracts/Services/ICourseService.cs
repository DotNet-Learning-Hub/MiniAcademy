using MiniAcademy.Common;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Domain.Core.Contracts.Services;

public interface ICourseService
{
    Result<List<CourseDto>> GetAll(decimal min=0, decimal max=9999999999999999.99m, bool available=false);
    Result<decimal> ActivePrice(int id);
    Result<bool> Exists(int id);
    Result<int> Save(Course item);
    Result<bool> Delete(int id);
}