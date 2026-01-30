using AttendanceAPI.Application.Commands;
using AttendanceAPI.Data;
using AttendanceAPI.Models;
using AttendanceAPI.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceAPI.Application.Handlers;

public class ApplyCorrectionCommandHandler : IRequestHandler<ApplyCorrectionCommand, Unit>
{
    private readonly AttendanceDbContext _context;
    private readonly IGovernanceService _governance;

    public ApplyCorrectionCommandHandler(AttendanceDbContext context, IGovernanceService governance)
    {
        _context = context;
        _governance = governance;
    }

    public async Task<Unit> Handle(ApplyCorrectionCommand request, CancellationToken cancellationToken)
    {
        var actor = await _context.Actors.FindAsync(new object[] { request.ActorId }, cancellationToken);
        if (actor == null) throw new KeyNotFoundException($"Actor {request.ActorId} not found.");

        var record = await _context.AttendanceRecords
            .Include(r => r.Versions)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

        if (record == null) throw new KeyNotFoundException($"Attendance record {request.Id} not found.");

        var latest = record.Versions.OrderByDescending(v => v.VersionId).FirstOrDefault();
        var currentState = latest != null ? latest.State : AttendanceState.Draft;

        if (!_governance.CanApplyCorrection(actor.Role, currentState, out var reason))
        {
            throw new InvalidOperationException(reason ?? "Correction not allowed by governance rules.");
        }

        // Create new version (never overwrite)
        var newVersion = new AttendanceVersion();
        newVersion.AttendanceRecordId = record.Id;
        newVersion.SetStudentAttendance(request.StudentAttendance);
        newVersion.State = AttendanceState.Corrected;
        newVersion.CreatedBy = request.ActorId;
        newVersion.CreatedAt = DateTime.UtcNow;

        _context.AttendanceVersions.Add(newVersion);

        // Append audit log
        var audit = new AuditLog
        {
            Action = "ApplyCorrection",
            ActorId = request.ActorId,
            Role = actor.Role,
            Timestamp = DateTime.UtcNow,
            AttendanceRecordId = record.Id,
            PreviousState = currentState,
            NewState = AttendanceState.Corrected
        };

        _context.AuditLogs.Add(audit);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
