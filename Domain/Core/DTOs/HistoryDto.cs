namespace MiniAcademy.Domain.Core.DTOs;

public record HistoryDto(string Title, string TeacherName, decimal OriginalPrice,
    decimal DiscountPercent, decimal FinalPrice, DateTime EnrollmentDate);