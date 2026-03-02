using Application.UseCaseStudent.Create;
using Application.UseCaseStudent.Get;
using Bd.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
[Route("api/students")]
public class StudentController(
    IMediator mediatR
) : ControllerBase
{
    private readonly IMediator _mediatR = mediatR;

    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentCommand request)
    {
        var studentId = await _mediatR.Send(request);
        return Ok(studentId);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GET(Guid id)
    {
        var command = new GetStudentCommand { StudentId = id };

        var student = await _mediatR.Send(command);
        return Ok(student);
    }
}