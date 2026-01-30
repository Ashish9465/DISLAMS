using AttendanceAPI.Application.Commands;
using AttendanceAPI.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public AttendanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAttendance([FromBody] CreateAttendanceCommand command)
    {

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetAttendance), new { id = result }, result);
    }

    [HttpPut("{id}/submit")]
    public async Task<IActionResult> SubmitAttendance(int id, [FromBody] SubmitAttendanceCommand command)
    {
        command.Id = id;
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPut("{id}/approve")]
    public async Task<IActionResult> ApproveAttendance(int id, [FromBody] ApproveAttendanceCommand command)
    {
        command.Id = id;
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPut("{id}/publish")]
    public async Task<IActionResult> PublishAttendance(int id, [FromBody] PublishAttendanceCommand command)
    {
        command.Id = id;
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPut("{id}/request-reopen")]
    public async Task<IActionResult> RequestReopen(int id, [FromBody] RequestReopenCommand command)
    {
        command.Id = id;
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPut("{id}/correct")]
    public async Task<IActionResult> ApplyCorrection(int id, [FromBody] ApplyCorrectionCommand command)
    {
        command.Id = id;
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAttendance(int id)
    {
        var query = new GetAttendanceQuery { Id = id };
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
