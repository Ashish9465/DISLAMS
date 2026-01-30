using AttendanceAPI.Models;
using MediatR;

namespace AttendanceAPI.Application.Commands;

public class ApplyCorrectionCommand : IRequest<Unit>
{
    public int Id { get; set; }
    public List<StudentAttendanceItem> StudentAttendance { get; set; } = new();
    public int ActorId { get; set; }
}
