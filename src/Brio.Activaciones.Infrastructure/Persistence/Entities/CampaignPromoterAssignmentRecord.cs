namespace Brio.Activaciones.Infrastructure.Persistence.Entities;

internal sealed class CampaignPromoterAssignmentRecord
{
    public Guid CampaignId { get; set; }

    public string PromoterId { get; set; } = string.Empty;
}
