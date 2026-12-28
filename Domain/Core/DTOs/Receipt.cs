namespace MiniAcademy.Domain.Core.DTOs;

public record Receipt(int EnrollmentId, decimal FinalPrice, string? Error);