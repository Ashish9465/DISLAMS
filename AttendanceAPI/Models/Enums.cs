namespace AttendanceAPI.Models;

public enum AttendanceState
{
    Draft,
    Submitted,
    Approved,
    Published,
    Locked,
    ReopenRequested,
    Corrected
}

public enum Role
{
    Teacher = 1,
    Admin = 2
}
public enum StudentAttendanceStatus
{
    Present = 1,
    Absent = 2,
    Late = 3,
    Excused = 4
}