using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
namespace AttendanceAPI.Models;

public class AttendanceVersion
{
    [Key]
    public int VersionId { get; set; }
    public int AttendanceRecordId { get; set; }
    public string StudentAttendance { get; set; } = string.Empty; // JSON string
    public AttendanceState State { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Reason { get; set; }

    // Navigation properties
    public AttendanceRecord AttendanceRecord { get; set; } = null!;

    // Helper methods
    public List<StudentAttendanceItem> GetStudentAttendance()
    {
        return JsonSerializer.Deserialize<List<StudentAttendanceItem>>(StudentAttendance) ?? new List<StudentAttendanceItem>();
    }

    public void SetStudentAttendance(List<StudentAttendanceItem> attendance)
    {
        StudentAttendance = JsonSerializer.Serialize(attendance, new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } });
    }
}

public class StudentAttendanceItem
{
    public int StudentId { get; set; }
    public StudentAttendanceStatus Status { get; set; }
}
