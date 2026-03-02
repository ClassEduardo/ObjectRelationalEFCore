using Application.DTOs;
using Bd.Entities;
using Bd.Repository;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.UseCaseStudent.Get;

public class GetStudentCommandHandler(
    IRepositoryBase<Student> studentRepository
) : IRequestHandler<GetStudentCommand, StudentDto>
{
    private readonly IRepositoryBase<Student> _studentRepository = studentRepository;
    public async Task<StudentDto> Handle(GetStudentCommand request, CancellationToken cancellationToken)
    {
        return await _studentRepository.FindAsync(
            s => s.Id == request.StudentId,
            s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                Enrollments = s.Enrollments 
                    .Select(e => new EnrollmentDto
                    {
                        Id = e.StudentId,
                        CourseId = e.CourseId
                    })
                    .ToList()
            }) ?? throw new Exception("Objeto não encontrado");
    }
}