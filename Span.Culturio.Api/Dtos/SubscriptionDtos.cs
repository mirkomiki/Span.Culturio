namespace Span.Culturio.Api.Dtos
{
    // DTO for creating a subscription
    public record CreateSubscriptionDto(
        int UserId,
        int PackageId,
        string Name
    );

    // DTO for tracking a visit
    public record TrackVisitDto(
        int SubscriptionId,
        int CultureObjectId
    );

    // DTO for activating a subscription
    public record ActivateSubscriptionDto(
        int SubscriptionId
    );
}
