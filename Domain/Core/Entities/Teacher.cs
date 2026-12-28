using MiniAcademy.Common;

namespace MiniAcademy.Domain.Core.Entities;

public class Teacher : BaseEntity
{
    public string FullName { get; set; } = "";
    public string Specialty { get; set; } = "";
    public bool IsActive { get; set; }
}