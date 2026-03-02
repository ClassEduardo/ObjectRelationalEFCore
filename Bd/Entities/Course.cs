namespace Bd.Entities;

public class Course
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Title { get; set; }
    public required int MaxNumberOfStudents { get; set; }
    public ICollection<Enrollment> Enrollments { get; private set; } = [];

    public void EnrollStudent(List<Guid> courses)
    {
        foreach (var courseId in courses)
        {
            Enrollments.Add(new Enrollment(Id, courseId));
        }
    }
}