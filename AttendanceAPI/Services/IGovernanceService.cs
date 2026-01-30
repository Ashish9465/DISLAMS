using AttendanceAPI.Models;

namespace AttendanceAPI.Services;

public interface IGovernanceService
{
    bool CanApplyCorrection(Role actorRole, AttendanceState currentState, out string? rejectionReason);
}
