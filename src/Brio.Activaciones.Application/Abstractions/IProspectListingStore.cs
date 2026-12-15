using Brio.Activaciones.Domain.Campaigns;

namespace Brio.Activaciones.Application.Abstractions;

public interface IProspectListingStore
{
    Task<Campaign?> FindCampaignByCodeAsync(string campaignCode, CancellationToken cancellationToken);

    Task<bool> IsPromoterAssignedAsync(
        string promoterId,
        Guid campaignId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ProspectListEntry>> ListAsync(
        Guid campaignId,
        int skip,
        int take,
        CancellationToken cancellationToken);
}
