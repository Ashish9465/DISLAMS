using AttendanceAPI.Application.Commands;
using AttendanceAPI.Data;
using AttendanceAPI.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceAPI.Application.Handlers;

public class ApproveAttendanceCommandHandler : IRequestHandler<ApproveAttendanceCommand, Unit>
{
    private readonly AttendanceDbContext _context;

    public ApproveAttendanceCommandHandler(AttendanceDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(ApproveAttendanceCommand request, CancellationToken cancellationToken)
    {
        var record = await _context.AttendanceRecords
            .Include(r => r.Versions)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

        if (record == null) throw new KeyNotFoundException($"Attendance record {request.Id} not found.");

        var latest = record.Versions.OrderByDescending(v => v.VersionId).FirstOrDefault();
        var currentState = latest != null ? latest.State : AttendanceState.Draft;

        // Only Submitted records can be approved
        if (currentState != AttendanceState.Submitted)
        {
            throw new InvalidOperationException("Only Submitted records may be approved.");
        }

        // For this simple implementation, we assume the approver is always an Admin
        // In a real system, we'd validate the role of the requester
        var actor = await _context.Actors.FirstOrDefaultAsync(a => a.Role == Role.Admin, cancellationToken);
        if (actor == null) throw new KeyNotFoundException("No Admin actor found in system.");

        // Create new version with Approved state
        var newVersion = new AttendanceVersion
        {
            AttendanceRecordId = record.Id,
            State = AttendanceState.Approved,
            CreatedBy = actor.Id,
            CreatedAt = DateTime.UtcNow
        };

        // Copy student attendance from latest version
        if (latest != null)
        {
            newVersion.SetStudentAttendance(latest.GetStudentAttendance());
        }

        _context.AttendanceVersions.Add(newVersion);

        // Append audit log
        var audit = new AuditLog
        {
            Action = "Approve",
            ActorId = actor.Id,
            Role = actor.Role,
            Timestamp = DateTime.UtcNow,
            AttendanceRecordId = record.Id,
            PreviousState = currentState,
            NewState = AttendanceState.Approved
        };

        _context.AuditLogs.Add(audit);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
