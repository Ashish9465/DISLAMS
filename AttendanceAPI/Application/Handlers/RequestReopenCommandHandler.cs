using AttendanceAPI.Application.Commands;
using AttendanceAPI.Data;
using AttendanceAPI.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceAPI.Application.Handlers;

public class RequestReopenCommandHandler : IRequestHandler<RequestReopenCommand, Unit>
{
    private readonly AttendanceDbContext _context;

    public RequestReopenCommandHandler(AttendanceDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(RequestReopenCommand request, CancellationToken cancellationToken)
    {
        var actor = await _context.Actors.FindAsync(new object[] { request.RequestedBy }, cancellationToken);
        if (actor == null) throw new KeyNotFoundException($"Actor {request.RequestedBy} not found.");
        if (actor.Role != Role.Teacher) throw new InvalidOperationException("Only teachers may request reopen.");

        var record = await _context.AttendanceRecords
            .Include(r => r.Versions)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

        if (record == null) throw new KeyNotFoundException($"Attendance record {request.Id} not found.");

        var latest = record.Versions.OrderByDescending(v => v.VersionId).FirstOrDefault();
        var currentState = latest != null ? latest.State : AttendanceState.Draft;

        // Only Locked or Published records can request reopen
        if (currentState != AttendanceState.Locked && currentState != AttendanceState.Published)
        {
            throw new InvalidOperationException("Only Locked or Published records may request reopen.");
        }

        // Create new version with ReopenRequested state
        var newVersion = new AttendanceVersion
        {
            AttendanceRecordId = record.Id,
            State = AttendanceState.ReopenRequested,
            CreatedBy = request.RequestedBy,
            CreatedAt = DateTime.UtcNow,
            Reason = request.Reason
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
            Action = "RequestReopen",
            ActorId = request.RequestedBy,
            Role = actor.Role,
            Timestamp = DateTime.UtcNow,
            AttendanceRecordId = record.Id,
            PreviousState = currentState,
            NewState = AttendanceState.ReopenRequested,
            Reason = request.Reason
        };

        _context.AuditLogs.Add(audit);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
