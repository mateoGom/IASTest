namespace Brio.Activaciones.Application.Prospects.RegisterProspect;

public sealed record RegisterProspectResult(
    Guid ProspectId,
    bool GiftDelivered,
    bool AlreadyRegistered,
    DateTimeOffset RegisteredAt);
