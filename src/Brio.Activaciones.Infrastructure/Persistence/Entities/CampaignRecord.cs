namespace Brio.Activaciones.Infrastructure.Persistence.Entities;

internal sealed class CampaignRecord
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string BrandName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public DateTimeOffset StartsAt { get; set; }

    public DateTimeOffset EndsAt { get; set; }

    public int MinimumAge { get; set; }

    public int? MaximumAge { get; set; }

    public int GiftQuota { get; set; }

    public int GiftsClaimed { get; set; }

    public string PolicyVersion { get; set; } = string.Empty;
}
