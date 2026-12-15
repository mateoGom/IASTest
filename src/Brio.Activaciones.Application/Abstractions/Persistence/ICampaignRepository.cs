using Brio.Activaciones.Domain.Campaigns;

namespace Brio.Activaciones.Application.Abstractions.Persistence;

public interface ICampaignRepository
{
    Task<Campaign?> FindByCodeAsync(
        string campaignCode,
        CancellationToken cancellationToken);

    Task<bool> IsPromoterAssignedAsync(
        string promoterId,
        Guid campaignId,
        CancellationToken cancellationToken);
}
