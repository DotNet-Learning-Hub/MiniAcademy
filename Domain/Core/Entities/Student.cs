using MiniAcademy.Common;

namespace MiniAcademy.Domain.Core.Entities;

public class Student : BaseEntity
{
    public string FullName { get; set; } = "";
    public string NationalCode { get; set; } = "";
    public string City { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public bool IsActive { get; set; }
}