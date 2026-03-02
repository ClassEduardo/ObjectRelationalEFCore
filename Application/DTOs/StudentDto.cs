namespace Application.DTOs;
public class StudentDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public IReadOnlyCollection<EnrollmentDto> Enrollments { get; init; }= [];
}