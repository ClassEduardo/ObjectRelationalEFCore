using MediatR;

namespace Application.UseCaseCourse.Create;

public class CreateCourseCommand : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public int MaxNumberOfStudents { get; set; }
}