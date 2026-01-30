using MediatR;

namespace AttendanceAPI.Application.Commands;

public class PublishAttendanceCommand : IRequest<Unit>
{
    public int Id { get; set; }
    public int PublishedBy { get; set; }
}
