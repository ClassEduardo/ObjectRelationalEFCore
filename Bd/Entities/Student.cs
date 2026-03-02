namespace Bd.Entities;

public class Student
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Email { get; set; }

    public ICollection<Enrollment> Enrollments { get; private set; } = [];

    public void EnrollStudent(List<Guid> courses)
    {
        foreach (var courseId in courses)
        {
            Enrollments.Add(new Enrollment(Id, courseId));
        }
    }
}