using System.ComponentModel.DataAnnotations;

namespace AttendanceAPI.Models;

public class Actor
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Role Role { get; set; }

    // Navigation properties
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
