using AttendanceAPI.Application.Commands;
using AttendanceAPI.Data;
using AttendanceAPI.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceAPI.Application.Handlers;

public class SubmitAttendanceCommandHandler : IRequestHandler<SubmitAttendanceCommand, Unit>
{
    private readonly AttendanceDbContext _context;

    public SubmitAttendanceCommandHandler(AttendanceDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(SubmitAttendanceCommand request, CancellationToken cancellationToken)
    {
        var record = await _context.AttendanceRecords
            .Include(r => r.Versions)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

        if (record == null) throw new KeyNotFoundException($"Attendance record {request.Id} not found.");

        var latest = record.Versions.OrderByDescending(v => v.VersionId).FirstOrDefault();
        var currentState = latest != null ? latest.State : AttendanceState.Draft;

        if (currentState != AttendanceState.Draft)
        {
            throw new InvalidOperationException("Only Draft records may be submitted.");
        }

        // Use the creator of the latest version (or record) as the actor performing submit
        var actorId = latest?.CreatedBy ?? record.CreatedBy;
        var actor = await _context.Actors.FindAsync(new object[] { actorId }, cancellationToken);
        if (actor == null) throw new KeyNotFoundException($"Actor {actorId} not found.");
        if (actor.Role != Role.Teacher) throw new InvalidOperationException("Only teachers may submit attendance.");

        // Create new version with Submitted state
        var newVersion = new AttendanceVersion
        {
            AttendanceRecordId = record.Id,
            State = AttendanceState.Submitted,
            CreatedBy = actor.Id,
            CreatedAt = DateTime.UtcNow
        };

        // copy student attendance from latest version if present
        if (latest != null)
        {
            newVersion.SetStudentAttendance(latest.GetStudentAttendance());
        }

        _context.AttendanceVersions.Add(newVersion);

        // Append audit log
        var audit = new AuditLog
        {
            Action = "Submit",
            ActorId = actor.Id,
            Role = actor.Role,
            Timestamp = DateTime.UtcNow,
            AttendanceRecordId = record.Id,
            PreviousState = currentState,
            NewState = AttendanceState.Submitted
        };

        _context.AuditLogs.Add(audit);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
