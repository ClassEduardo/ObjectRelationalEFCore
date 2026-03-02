namespace Bd.Entities;

public class Enrollment(Guid studentId, Guid courseId)
{
    public Guid StudentId { get; set; } = studentId;
    public Student Student { get; set; } = null!;

    public Guid CourseId { get; set; } = courseId;
    public Course Course { get; set; } = null!;
}