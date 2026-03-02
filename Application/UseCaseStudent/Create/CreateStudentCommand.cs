using MediatR;

namespace Application.UseCaseStudent.Create;

public class CreateStudentCommand : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public List<Guid> CoursesId { get; set; } = [];
}