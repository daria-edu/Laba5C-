using DAL;

namespace BLL;

public class StudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public void AddStudents(List<Student> students)
    {
        if (students == null) throw new ArgumentNullException(nameof(students));
        _repository.SaveAll(students);
    }

    // Головна операція за варіантом 14
    public List<Student> Get4thYearStudentsWithoutScholarship()
    {
        var allStudents = _repository.GetAll();
        return allStudents
            .Where(s => s.Course == 4 && s.Scholarship == 0)
            .ToList();
    }

    public int Count4thYearStudentsWithoutScholarship()
    {
        return Get4thYearStudentsWithoutScholarship().Count;
    }
}