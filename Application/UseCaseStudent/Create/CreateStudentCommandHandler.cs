using Bd.Entities;
using Bd.Repository;
using MediatR;

namespace Application.UseCaseStudent.Create;

public class CreateStudentCommandHandler(
    IRepositoryBase<Student> studentRepository
) : IRequestHandler<CreateStudentCommand, Guid>
{
    private readonly IRepositoryBase<Student> _studentRepository = studentRepository;

    public async Task<Guid> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = new Student
        {
            Name = request.Name,
            Email = request.Email
        };

        student.EnrollStudent(request.CoursesId);

        await _studentRepository.AddAsync(student);

        return student.Id;
    }
}