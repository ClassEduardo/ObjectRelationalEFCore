namespace Application.DTOs;

public class EnrollmentDto
{
    public Guid Id { get; init; }

    public Guid CourseId { get; init; }

    public DateTime EnrolledAt { get; init; }
}