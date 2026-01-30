using MediatR;

namespace AttendanceAPI.Application.Commands;

public class ApproveAttendanceCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
