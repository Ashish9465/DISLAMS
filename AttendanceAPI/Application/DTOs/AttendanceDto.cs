using AttendanceAPI.Models;

namespace AttendanceAPI.Application.DTOs;

public class AttendanceDto
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public DateTime Date { get; set; }
    public int TeacherId { get; set; }
    public AttendanceState CurrentState { get; set; }
    public List<StudentAttendanceItem> StudentAttendance { get; set; } = new();
    public List<AuditLogDto> AuditLogs { get; set; } = new();
}

public class AuditLogDto
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public int ActorId { get; set; }
    public Role Role { get; set; }
    public DateTime Timestamp { get; set; }
    public AttendanceState PreviousState { get; set; }
    public AttendanceState NewState { get; set; }
    public string? Reason { get; set; }
}
