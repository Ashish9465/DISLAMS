using MediatR;

namespace AttendanceAPI.Application.Commands;

public class SubmitAttendanceCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
