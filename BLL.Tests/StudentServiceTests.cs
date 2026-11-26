using BLL;
using DAL;
using Xunit;

namespace BLL.Tests;

public class StubStudentRepository : IStudentRepository
{
    private List<Student> _data;
    public StubStudentRepository(List<Student> initialData) => _data = initialData;
    public List<Student> GetAll() => _data;
    public void SaveAll(List<Student> students) => _data = students;
}

public class StudentServiceTests
{
    [Fact]
    public void Count4thYearWithoutScholarship_ReturnsCorrectCount()
    {
        var fakeData = new List<Student>
        {
            new Student { LastName = "А", Course = 4, Scholarship = 0 },    // Підходить
            new Student { LastName = "Б", Course = 4, Scholarship = 1500 }, // Має стипендію
            new Student { LastName = "В", Course = 4, Scholarship = 0 },    // Підходить
            new Student { LastName = "Г", Course = 3, Scholarship = 0 }     // Не 4 курс
        };
        var stubRepo = new StubStudentRepository(fakeData);
        var service = new StudentService(stubRepo);

        int count = service.Count4thYearStudentsWithoutScholarship();
        var list = service.Get4thYearStudentsWithoutScholarship();

        Assert.Equal(2, count);
        Assert.Equal("А", list[0].LastName);
        Assert.Equal("В", list[1].LastName);
    }

    [Fact]
    public void AddStudents_NullList_ThrowsArgumentNullException()
    {
        var stubRepo = new StubStudentRepository(new List<Student>());
        var service = new StudentService(stubRepo);

        Assert.Throws<ArgumentNullException>(() => service.AddStudents(null!));
    }

    [Fact]
    public void Mountaineer_GoToMountains_ChecksEquipment()
    {

        var readyMountaineer = new Mountaineer { Name = "Тарас", HasEquipment = true };
        var unreadyMountaineer = new Mountaineer { Name = "Ігор", HasEquipment = false };

        string res1 = readyMountaineer.GoToMountains();
        string res2 = unreadyMountaineer.GoToMountains();

        Assert.Contains("йде в похід", res1);
        Assert.Contains("не може піти", res2);
    }

    [Fact]
    public void Entities_Draw_ReturnsExpectedStrings()
    {
  
        IDrawable student = new Student { LastName = "Іванов", FirstName = "Іван" };
        IDrawable postman = new Postman { Name = "Петро" };

        Assert.Contains("малює картину", student.Draw());
        Assert.Contains("малює схему", postman.Draw());
    }
}