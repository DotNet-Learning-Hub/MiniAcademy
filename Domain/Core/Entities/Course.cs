using MiniAcademy.Common;

namespace MiniAcademy.Domain.Core.Entities;

public class Course : BaseEntity
{
    public string Title { get; set; } = "";
    public int TeacherId { get; set; }
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public bool IsActive { get; set; }
}