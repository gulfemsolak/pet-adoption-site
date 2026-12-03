using System;

namespace PetAdoption.Core.Authorization;

public class AuthorizationService
{
    public void EnsureAuthorized(Role role, ProtectedAction action)
    {
        if (!Enum.IsDefined(typeof(Role), role))
        {
            throw new UnauthorizedAccessException($"Role '{role}' is not recognized.");
        }

        if (!Enum.IsDefined(typeof(ProtectedAction), action))
        {
            throw new UnauthorizedAccessException($"Action '{action}' is not recognized.");
        }

        switch (action)
        {
            case ProtectedAction.StaffOperation:
                if (role != Role.Staff && role != Role.Admin)
                {
                    throw new UnauthorizedAccessException($"Role '{role}' is not authorized for staff operations.");
                }
                break;

            case ProtectedAction.ApplicantOperation:
                if (role != Role.Applicant && role != Role.Staff && role != Role.Admin)
                {
                    throw new UnauthorizedAccessException($"Role '{role}' is not authorized for applicant operations.");
                }
                break;

            default:
                throw new UnauthorizedAccessException($"Action '{action}' is not authorized.");
        }
    }
}