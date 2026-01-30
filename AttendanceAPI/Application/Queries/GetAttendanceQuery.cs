using AttendanceAPI.Application.DTOs;
using MediatR;

namespace AttendanceAPI.Application.Queries;

public class GetAttendanceQuery : IRequest<AttendanceDto>
{
    public int Id { get; set; }
}
