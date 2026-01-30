using AttendanceAPI.Application.DTOs;
using AttendanceAPI.Application.Queries;
using AttendanceAPI.Data;
using AttendanceAPI.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceAPI.Application.Handlers;

public class GetAttendanceQueryHandler : IRequestHandler<GetAttendanceQuery, AttendanceDto>
{
    private readonly AttendanceDbContext _context;

    public GetAttendanceQueryHandler(AttendanceDbContext context)
    {
        _context = context;
    }

    public async Task<AttendanceDto> Handle(GetAttendanceQuery request, CancellationToken cancellationToken)
    {
        var record = await _context.AttendanceRecords
            .Include(ar => ar.Versions)
            .Include(ar => ar.AuditLogs)
            .FirstOrDefaultAsync(ar => ar.Id == request.Id, cancellationToken);

        if (record == null)
        {
            throw new KeyNotFoundException($"Attendance record with ID {request.Id} not found.");
        }

        var latestVersion = record.Versions.OrderByDescending(v => v.VersionId).FirstOrDefault();

        return new AttendanceDto
        {
            Id = record.Id,
            ClassId = record.ClassId,
            Date = record.Date,
            TeacherId = record.TeacherId,
            CurrentState = latestVersion != null ? latestVersion.State : AttendanceState.Draft,
            StudentAttendance = latestVersion != null ? latestVersion.GetStudentAttendance() : new List<StudentAttendanceItem>(),
            AuditLogs = record.AuditLogs.Select(al => new AuditLogDto
            {
                Id = al.Id,
                Action = al.Action,
                ActorId = al.ActorId,
                Role = al.Role,
                Timestamp = al.Timestamp,
                PreviousState = al.PreviousState,
                NewState = al.NewState,
                Reason = al.Reason
            }).ToList()
        };
    }
}
