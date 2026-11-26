using System.Text.Json;

namespace DAL;

public interface IStudentRepository
{
    List<Student> GetAll();
    void SaveAll(List<Student> students);
}

public class FileStudentRepository : IStudentRepository
{
    private readonly string _filePath;

    public FileStudentRepository(string filePath = "students.json")
    {
        _filePath = filePath;
    }

    public List<Student> GetAll()
    {
        if (!File.Exists(_filePath)) return new List<Student>();
        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
    }

    public void SaveAll(List<Student> students)
    {
        string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
}