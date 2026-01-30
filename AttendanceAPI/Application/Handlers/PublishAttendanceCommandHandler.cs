using AttendanceAPI.Application.Commands;
using AttendanceAPI.Data;
using AttendanceAPI.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceAPI.Application.Handlers;

public class PublishAttendanceCommandHandler : IRequestHandler<PublishAttendanceCommand, Unit>
{
    private readonly AttendanceDbContext _context;

    public PublishAttendanceCommandHandler(AttendanceDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(PublishAttendanceCommand request, CancellationToken cancellationToken)
    {
        var actor = await _context.Actors.FindAsync(new object[] { request.PublishedBy }, cancellationToken);
        if (actor == null) throw new KeyNotFoundException($"Actor {request.PublishedBy} not found.");
        if (actor.Role != Role.Admin) throw new InvalidOperationException("Only admins may publish attendance.");

        var record = await _context.AttendanceRecords
            .Include(r => r.Versions)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

        if (record == null) throw new KeyNotFoundException($"Attendance record {request.Id} not found.");

        var latest = record.Versions.OrderByDescending(v => v.VersionId).FirstOrDefault();
        var currentState = latest != null ? latest.State : AttendanceState.Draft;

        // Only Approved records can be published
        if (currentState != AttendanceState.Approved)
        {
            throw new InvalidOperationException("Only Approved records may be published.");
        }

        // Create new version with Published state
        var newVersion = new AttendanceVersion
        {
            AttendanceRecordId = record.Id,
            State = AttendanceState.Published,
            CreatedBy = request.PublishedBy,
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
            Action = "Publish",
            ActorId = request.PublishedBy,
            Role = actor.Role,
            Timestamp = DateTime.UtcNow,
            AttendanceRecordId = record.Id,
            PreviousState = currentState,
            NewState = AttendanceState.Published
        };

        _context.AuditLogs.Add(audit);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
