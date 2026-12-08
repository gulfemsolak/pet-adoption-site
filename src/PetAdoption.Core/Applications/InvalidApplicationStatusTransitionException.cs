namespace PetAdoption.Core.Applications;

public sealed class InvalidApplicationStatusTransitionException(string current, string target)
    : InvalidOperationException($"The application cannot move from {current} to {target}.");
