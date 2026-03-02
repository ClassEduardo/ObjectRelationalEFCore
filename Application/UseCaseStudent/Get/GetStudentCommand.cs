using Application.DTOs;
using Bd.Entities;
using MediatR;

namespace Application.UseCaseStudent.Get;

public class GetStudentCommand : IRequest<StudentDto>
{
    public Guid StudentId { get; set; }
}