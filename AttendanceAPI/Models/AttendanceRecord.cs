using System.ComponentModel.DataAnnotations;

namespace AttendanceAPI.Models;

public class AttendanceRecord
{
    [Key]
    public int Id { get; set; }
    public int ClassId { get; set; }
    public DateTime Date { get; set; }
    public int TeacherId { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedBy { get; set; }

    // Navigation properties
    public Actor Teacher { get; set; } = null!;
    public ICollection<AttendanceVersion> Versions { get; set; } = new List<AttendanceVersion>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
