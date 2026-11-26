using System.Text;
using BLL;
using DAL;

Console.OutputEncoding = Encoding.UTF8;

IStudentRepository repo = new FileStudentRepository("students.json");
StudentService service = new StudentService(repo);

var students = new List<Student>
{
    new Student { LastName = "Іваненко", FirstName = "Іван", Course = 4, StudentCard = "КВ111", Scholarship = 0, Passport = "АА123456" },
    new Student { LastName = "Петренко", FirstName = "Олена", Course = 4, StudentCard = "КВ222", Scholarship = 2000, Passport = "АВ654321" },
    new Student { LastName = "Сидоренко", FirstName = "Максим", Course = 4, StudentCard = "КВ333", Scholarship = 0, Passport = "АС987654" },
    new Student { LastName = "Коваль", FirstName = "Анна", Course = 2, StudentCard = "КВ444", Scholarship = 0, Passport = "АЕ112233" }
};

service.AddStudents(students);

var targetStudents = service.Get4thYearStudentsWithoutScholarship();
Console.WriteLine($"Кількість студентів 4-го курсу без стипендії: {service.Count4thYearStudentsWithoutScholarship()}");
foreach (var s in targetStudents)
{
    Console.WriteLine($"- {s.LastName} {s.FirstName}, квиток: {s.StudentCard}, паспорт: {s.Passport}");
}

Console.WriteLine("\n--- Додаткові сутності та вміння ---");
var postman = new Postman { Name = "Олег" };
var mountaineer1 = new Mountaineer { Name = "Тарас", HasEquipment = true };
var mountaineer2 = new Mountaineer { Name = "Денис", HasEquipment = false };

Console.WriteLine(postman.DeliverMail());
Console.WriteLine(mountaineer1.GoToMountains());
Console.WriteLine(mountaineer2.GoToMountains());

List<IDrawable> artists = new() { students[0], postman, mountaineer1 };
foreach (var artist in artists)
{
    Console.WriteLine(artist.Draw());
}