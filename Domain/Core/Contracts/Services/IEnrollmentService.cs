using MiniAcademy.Common;
using MiniAcademy.Domain.Core.DTOs;

namespace MiniAcademy.Domain.Core.Contracts.Services;

public interface IEnrollmentService
{
    Result<EnrollmentDetailsDto> GetById(int id);
    Result<decimal> Quote(int courseId, decimal discount);
    Result<Receipt> Enroll(int studentId, int courseId, decimal discount);
    Result<Profile> Profile(int id);
    Result<int> Count(int id);
}