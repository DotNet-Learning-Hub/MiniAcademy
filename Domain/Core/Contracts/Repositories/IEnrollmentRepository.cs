using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Domain.Core.Contracts.Repositories;

public interface IEnrollmentRepository
{
    Enrollment? GetById(int id);
    decimal Quote(decimal price, decimal discount);
    Receipt Enroll(int studentId, int courseId, decimal discount);
    Profile? Profile(int studentId);
    int Count(int courseId);
}