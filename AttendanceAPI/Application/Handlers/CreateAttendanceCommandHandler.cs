using AttendanceAPI.Application.Commands;
using AttendanceAPI.Data;
using AttendanceAPI.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AttendanceAPI.Application.Handlers;

public class CreateAttendanceCommandHandler : IRequestHandler<CreateAttendanceCommand, int>
{
    private readonly AttendanceDbContext _context;

    public CreateAttendanceCommandHandler(AttendanceDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateAttendanceCommand request, CancellationToken cancellationToken)
    {
        // Validate creator (actor) exists and is a teacher
        var creator = await _context.Actors.FindAsync(new object[] { request.CreatedBy }, cancellationToken);
        if (creator == null)
            throw new InvalidOperationException($"Actor with Id {request.CreatedBy} not found.");
        if (creator.Role != Role.Teacher)
            throw new InvalidOperationException("Only teachers can create attendance records.");

        // Validate teacher exists
        var teacher = await _context.Actors.FindAsync(new object[] { request.TeacherId }, cancellationToken);
        if (teacher == null)
            throw new InvalidOperationException($"Teacher with Id {request.TeacherId} not found.");

        // Check if updating existing record
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existingRecord = await _context.AttendanceRecords.FindAsync(new object[] { request.Id.Value }, cancellationToken);
            if (existingRecord == null)
                throw new InvalidOperationException($"Attendance record with Id {request.Id.Value} not found.");

            // Get the latest version to check its status
            var latestVersion = await _context.AttendanceVersions
                .Where(v => v.AttendanceRecordId == request.Id.Value)
                .OrderByDescending(v => v.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestVersion?.State == AttendanceState.Published)
                throw new InvalidOperationException("Cannot update a published attendance record.");

            // Update existing record
            existingRecord.ClassId = request.ClassId;
            existingRecord.Date = request.Date;
            existingRecord.TeacherId = request.TeacherId;

            _context.AttendanceRecords.Update(existingRecord);
            await _context.SaveChangesAsync(cancellationToken);

            // Create new version
            var newVersion = new AttendanceVersion
            {
                AttendanceRecordId = existingRecord.Id,
                State = AttendanceState.Draft,
                CreatedBy = request.CreatedBy,
                CreatedAt = DateTime.UtcNow
            };
            newVersion.SetStudentAttendance(request.StudentAttendance);

            _context.AttendanceVersions.Add(newVersion);
            await _context.SaveChangesAsync(cancellationToken);

            // Log the update action
            var updateAuditLog = new AuditLog
            {
                Action = "Updated",
                ActorId = request.CreatedBy,
                Role = creator.Role,
                Timestamp = DateTime.UtcNow,
                AttendanceRecordId = existingRecord.Id,
                PreviousState = latestVersion?.State ?? AttendanceState.Draft,
                NewState = AttendanceState.Draft
            };

            _context.AuditLogs.Add(updateAuditLog);
            await _context.SaveChangesAsync(cancellationToken);

            return existingRecord.Id;
        }

        // Create new record
        var record = new AttendanceRecord
        {
            ClassId = request.ClassId,
            Date = request.Date,
            TeacherId = request.TeacherId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = request.CreatedBy
        };

        _context.AttendanceRecords.Add(record);
        await _context.SaveChangesAsync(cancellationToken);

        // Create initial version
        var version = new AttendanceVersion
        {
            AttendanceRecordId = record.Id,
            State = AttendanceState.Draft,
            CreatedBy = request.CreatedBy,
            CreatedAt = DateTime.UtcNow
        };
        version.SetStudentAttendance(request.StudentAttendance);

        _context.AttendanceVersions.Add(version);
        await _context.SaveChangesAsync(cancellationToken);

        // Log the action
        var auditLog = new AuditLog
        {
            Action = "Created",
            ActorId = request.CreatedBy,
            Role = creator.Role,
            Timestamp = DateTime.UtcNow,
            AttendanceRecordId = record.Id,
            PreviousState = AttendanceState.Draft,
            NewState = AttendanceState.Draft
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync(cancellationToken);

        return record.Id;
    }
}
