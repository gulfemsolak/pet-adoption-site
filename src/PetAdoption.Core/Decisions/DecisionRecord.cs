using System;
using PetAdoption.Core.Authorization;

namespace PetAdoption.Core.Decisions;

public sealed record DecisionRecord(
    string ApplicationId,
    DecisionOutcome Outcome,
    Role DecidedByRole,
    string Reason,
    DateTimeOffset DecidedAtUtc
);