using AttendanceAPI.Models;

namespace AttendanceAPI.Services;

public class GovernanceService : IGovernanceService
{
    // Simple rules for correction:
    // - Admin can always apply corrections
    // - Teacher can apply corrections only when current state is Submitted or ReopenRequested
    // - Locked state disallows corrections
    public bool CanApplyCorrection(Role actorRole, AttendanceState currentState, out string? rejectionReason)
    {
        rejectionReason = null;

        if (currentState == AttendanceState.Locked)
        {
            rejectionReason = "Record is locked and cannot be corrected.";
            return false;
        }

        if (actorRole == Role.Admin)
        {
            return true;
        }

        if (actorRole == Role.Teacher)
        {
            if (currentState == AttendanceState.Submitted || currentState == AttendanceState.ReopenRequested)
            {
                return true;
            }

            rejectionReason = "Teachers may only apply corrections when attendance is Submitted or ReopenRequested.";
            return false;
        }

        rejectionReason = "Actor role not allowed to apply corrections.";
        return false;
    }
}
