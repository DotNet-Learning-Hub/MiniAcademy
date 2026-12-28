namespace MiniAcademy.Domain.Core.DTOs;

public record Profile(StudentDto Student, List<HistoryDto> Courses);