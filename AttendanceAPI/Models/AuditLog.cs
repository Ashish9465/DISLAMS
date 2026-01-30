using System.ComponentModel.DataAnnotations;

namespace AttendanceAPI.Models;

public class AuditLog
{
    [Key]
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public int ActorId { get; set; }
    public Role Role { get; set; }
    public DateTime Timestamp { get; set; }
    public int AttendanceRecordId { get; set; }
    public AttendanceState PreviousState { get; set; }
    public AttendanceState NewState { get; set; }
    public string? Reason { get; set; }

    // Navigation properties
    public Actor Actor { get; set; } = null!;
    public AttendanceRecord AttendanceRecord { get; set; } = null!;
}
