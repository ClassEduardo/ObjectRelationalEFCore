using Application.UseCaseStudent.Create;
using Bd.Entities;
using Bd.Repository;
using MediatR;

namespace Application.UseCaseCourse.Create;

public class CreateCourseCommandHandler(
    IRepositoryBase<Course> courseRepository
) : IRequestHandler<CreateCourseCommand, Guid>
{
    private readonly IRepositoryBase<Course> _courseRepository = courseRepository;
    public async Task<Guid> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = new Course
        {
            Title = request.Name,
            MaxNumberOfStudents = request.MaxNumberOfStudents
        };

        await _courseRepository.AddAsync(course);

        return course.Id;
    }
}