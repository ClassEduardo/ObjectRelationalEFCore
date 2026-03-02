using Application.UseCaseCourse.Create;
using Bd.Entities;
using Bd.Repository;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
[Route("api/courses")]
public class CourseController(
    IMediator mediator
) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create(CreateCourseCommand request)
    {
        var courseId = await _mediator.Send(request);
        return Ok(courseId);
    }
}