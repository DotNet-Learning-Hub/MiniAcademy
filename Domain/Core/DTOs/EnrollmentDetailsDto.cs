namespace MiniAcademy.Domain.Core.DTOs;

public record EnrollmentDetailsDto(
    int EnrollmentId,
    int StudentId,
    int CourseId,
    DateTime EnrollmentDate,
    decimal OriginalPrice,
    decimal DiscountPercent,
    decimal FinalPrice);