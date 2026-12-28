using static ConsoleKit;
using System.Globalization;
using Microsoft.Data.SqlClient;
using MiniAcademy.Common;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.Contracts.Services;
using MiniAcademy.Domain.Core.Entities;
using MiniAcademy.Domain.Services;
using MiniAcademy.Infrastructure.Repositories;

string cs = Environment.GetEnvironmentVariable("ACADEMY_SQL") ??
            @"Server=MOHAMMAD\SQLSERVER2025;Database=MiniAcademyClass;Integrated Security=True;TrustServerCertificate=True";

// Repositories
IStudentRepository studentRepo = new StudentRepository(cs);
ITeacherRepository teacherRepo = new TeacherRepository(cs);
ICourseRepository courseRepo = new CourseRepository(cs);
IEnrollmentRepository enrollmentRepo = new EnrollmentRepository(cs);
IAccountRepository accountRepo = new AccountRepository(cs);

// Services
IStudentService students = new StudentService(studentRepo);
ITeacherService teachers = new TeacherService(teacherRepo);
ICourseService courses = new CourseService(courseRepo, teachers);
IEnrollmentService enrollment = new EnrollmentService(enrollmentRepo, students, courses);
IAccountService auth = new AccountService(accountRepo);

// Console
ConfigureUtf8();
ApplyTheme(ConsoleTheme.Sunset);
Title("MiniAcademy");
while (true)
{
    try
    {
        var choice = Select("Operator", "Register", "Login", "Quit");
        if (choice == "Quit") return;
        var name = ReadText("Username");
        var password = Secret();
        if (choice == "Register") Show(auth.Register(name, password));
        else if (Show(auth.Login(name, password))) Home();
    }
    catch (SqlException ex)
    {
        if (ex.Number is 2601 or 2627) Error("Duplicate username or national code.");
        else if (ex.Number == 547) Error("Check related records or constraints.");
        else Error($"Database error ({ex.Number}). Check server and setup.");
    }
    catch (Exception ex) { Error($"Unexpected error ({ex.GetType().Name})."); }
}

void Home()
{
    while (true)
    {
        switch (Select("Academy", "Students", "Teachers", "Courses", "Enrollment",
            "Accounts", "Logout"))
        {
            case "Students": StudentMenu(); break;
            case "Teachers": TeacherMenu(); break;
            case "Courses": CourseMenu(); break;
            case "Enrollment": EnrollMenu(); break;
            case "Accounts": Rows(auth.Accounts()); break;
            default: return;
        }
    }
}

void StudentMenu()
{
    switch (Menu("Students", "All", "By ID", "City", "National code", "No courses",
        "Add / Replace", "Deactivate", "Delete", "Back"))
    {
        case 1: Rows(students.GetAll()); break;
        case 2: Show(students.GetById(Id())); break;
        case 3: Rows(students.GetAll(city:ReadText("City"))); break;
        case 4: Rows(students.GetAll(code:ReadText("Code"))); break;
        case 5: Rows(students.GetAll(unregistered:true)); break;
        case 6:
            Show(students.Save(new Student {
                Id=EditId(), FullName=ReadText("Name"), NationalCode=ReadText("Code"),
                City=ReadText("City"), BirthDate=Birth(), IsActive=Confirm("Active?")
            }));
            break;
        case 7: Show(students.Deactivate(Id())); break;
        case 8: Delete("Student"); break;
    }
}

void TeacherMenu()
{
    switch (Menu("Teachers", "All", "Search", "Add / Replace", "Delete", "Back"))
    {
        case 1: Rows(teachers.GetAll()); break;
        case 2: Rows(teachers.GetAll(ReadText("Name"))); break;
        case 3:
            Show(teachers.Save(new Teacher {
                Id=EditId(), FullName=ReadText("Name"),
                Specialty=ReadText("Specialty"), IsActive=Confirm("Active?")
            }));
            break;
        case 4: Delete("Teacher"); break;
    }
}

void CourseMenu()
{
    switch (Menu("Courses", "Ranked report", "Available", "Price range",
        "Add / Replace", "Delete", "Back"))
    {
        case 1: Rows(courses.GetAll()); break;
        case 2: Rows(courses.GetAll(available:true)); break;
        case 3: Rows(courses.GetAll(Number("Min"),Number("Max"))); break;
        case 4:
            Show(courses.Save(new Course {
                Id=EditId(), Title=ReadText("Title"), TeacherId=Id("Teacher ID"),
                Price=Number("Price"), Capacity=ReadInt("Capacity",1), IsActive=Confirm("Active?")
            }));
            break;
        case 5: Delete("Course"); break;
    }
}

void EnrollMenu()
{
    switch (Menu("Enrollment", "Quote", "Enroll", "Profile", "Roster", "Count", "By enrollment ID", "Back"))
    {
        case 1: Show(enrollment.Quote(Id("Course ID"), Number("Discount %"))); break;
        case 2:
            Show(enrollment.Enroll(Id("Student ID"), Id("Course ID"), Number("Discount %")));
            break;
        case 3:
            var result = enrollment.Profile(Id("Student ID"));
            if (!result.IsSuccess) Error(result.Message!);
            else
            {
                WriteLine(result.Data!.Student);
                WriteTable(result.Data.Courses);
            }
            break;
        case 4: Rows(students.GetAll(course:Id("Course ID"))); break;
        case 5: Show(enrollment.Count(Id("Course ID"))); break;
        case 6:
            var details = enrollment.GetById(Id("Enrollment ID"));
            if (!details.IsSuccess) Error(details.Message!);
            else
            {
                var row = details.Data!;
                KeyValue("Enrollment ID", row.EnrollmentId);
                KeyValue("Student ID", row.StudentId);
                KeyValue("Course ID", row.CourseId);
                KeyValue("Date (UTC)", row.EnrollmentDate.ToString("yyyy-MM-dd HH:mm"));
                KeyValue("Original price", row.OriginalPrice);
                KeyValue("Discount %", row.DiscountPercent);
                KeyValue("Final price", row.FinalPrice);
            }
            break;
    }
}

void Delete(string kind)
{
    int id = Id();
    if (!Confirm($"Delete {kind} {id}?")) return;
    switch (kind)
    {
        case "Student": Show(students.Delete(id)); break;
        case "Teacher": Show(teachers.Delete(id)); break;
        case "Course": Show(courses.Delete(id)); break;
    }
}

static int Id(string label="ID") => ReadInt(label,1);
static int EditId() => ReadInt("0 to add, existing ID to replace ALL fields",0);

static bool Show<T>(Result<T> result)
{
    if (result.IsSuccess) Success($"OK | {result.Data}");
    else Error(result.Message!);
    return result.IsSuccess;
}

static void Rows<T>(Result<List<T>> result)
{
    if (!result.IsSuccess) Error(result.Message!);
    else if (result.Data!.Count == 0) Info("No rows.");
    else WriteTable(result.Data);
}

static decimal Number(string label)
{
    decimal value;
    while (!decimal.TryParse(ReadText(label), NumberStyles.AllowDecimalPoint |
        NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value))
        Error("Try a number like 12.50");
    return value;
}

static DateTime Birth()
{
    DateTime date;
    while (!DateTime.TryParseExact(ReadText("Birth yyyy-MM-dd"), "yyyy-MM-dd",
        CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
        Error("Use yyyy-MM-dd");
    return date;
}

static string Secret()
{
    Write("Passphrase: ");
    var value = new System.Text.StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.Enter) { WriteLine(); return value.ToString(); }
        if (key.Key == ConsoleKey.Backspace && value.Length > 0) value.Length--;
        else if (!char.IsControl(key.KeyChar)) value.Append(key.KeyChar);
    }
}
