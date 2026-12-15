using Brio.Activaciones.Domain.Campaigns;
using Brio.Activaciones.Domain.Common;
using Brio.Activaciones.Domain.Prospects;

namespace Brio.Activaciones.Application.Abstractions;

public interface IProspectRegistrationStore
{
    Task<Campaign?> FindCampaignByCodeAsync(string campaignCode, CancellationToken cancellationToken);

    Task<bool> IsPromoterAssignedAsync(
        string promoterId,
        Guid campaignId,
        CancellationToken cancellationToken);

    Task<Prospect?> FindByDocumentAsync(
        Guid campaignId,
        DocumentIdentifier document,
        CancellationToken cancellationToken);

    Task SaveAsync(
        Campaign campaign,
        Prospect prospect,
        CancellationToken cancellationToken);
}
