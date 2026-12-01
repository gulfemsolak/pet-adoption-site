using PetAdoption.Core.Placement;

namespace PetAdoption.Tests.Placement;

public class PlacementStateTransitionTests
{
    [Fact]
    public void Confirm_WhenPlacementIsPending_ChangesStatusToConfirmed()
    {
        var placement = PlacementRecord.CreatePending(
            Guid.NewGuid(),
            Guid.NewGuid());

        placement.Confirm(DateTimeOffset.Parse("2026-12-08T10:00:00Z"));

        Assert.Equal(PlacementStatus.Confirmed, placement.Status);
        Assert.Equal(
            DateTimeOffset.Parse("2026-12-08T10:00:00Z"),
            placement.ConfirmedAt);
    }

    [Fact]
    public void Confirm_WhenPlacementIsCancelled_ThrowsInvalidTransition()
    {
        var placement = PlacementRecord.CreatePending(
            Guid.NewGuid(),
            Guid.NewGuid());
        placement.Cancel();

        var exception = Assert.Throws<InvalidPlacementTransitionException>(
            () => placement.Confirm(DateTimeOffset.UtcNow));

        Assert.Equal(PlacementStatus.Cancelled, exception.CurrentStatus);
        Assert.Equal(PlacementStatus.Confirmed, exception.RequestedStatus);
    }

    [Fact]
    public void Cancel_WhenPlacementIsConfirmed_ThrowsInvalidTransition()
    {
        var placement = PlacementRecord.CreatePending(
            Guid.NewGuid(),
            Guid.NewGuid());
        placement.Confirm(DateTimeOffset.UtcNow);

        Assert.Throws<InvalidPlacementTransitionException>(
            placement.Cancel);
    }
}
