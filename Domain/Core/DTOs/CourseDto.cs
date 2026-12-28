namespace MiniAcademy.Domain.Core.DTOs;

public record CourseDto(int CourseId, string Title, string TeacherName, decimal Price,
    int Capacity, int Taken, int Remaining, decimal Revenue, bool IsActive);