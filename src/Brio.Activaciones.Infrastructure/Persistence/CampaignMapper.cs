using Brio.Activaciones.Domain.Campaigns;
using Brio.Activaciones.Infrastructure.Persistence.Entities;

namespace Brio.Activaciones.Infrastructure.Persistence;

internal static class CampaignMapper
{
    public static Campaign ToDomain(CampaignRecord record)
    {
        return Campaign.Create(
            record.Code,
            record.BrandName,
            record.Name,
            record.StartsAt,
            record.EndsAt,
            record.MinimumAge,
            record.MaximumAge,
            record.GiftQuota,
            record.PolicyVersion,
            record.GiftsClaimed,
            record.Id);
    }
}
