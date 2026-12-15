namespace Brio.Activaciones.Domain.Prospects;

public sealed record PolicyConsent(
    bool Accepted,
    string Version,
    DateTimeOffset AcceptedAt,
    string PromoterId);
