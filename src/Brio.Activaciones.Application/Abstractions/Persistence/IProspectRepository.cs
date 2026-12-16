using Brio.Activaciones.Domain.Common;
using Brio.Activaciones.Domain.Prospects;

namespace Brio.Activaciones.Application.Abstractions.Persistence;

public interface IProspectRepository
{
    Task<Prospect?> FindByDocumentAsync(
        Guid campaignId,
        DocumentIdentifier document,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ProspectListEntry>> ListAsync(
        Guid campaignId,
        int skip,
        int take,
        CancellationToken cancellationToken);

    Task<bool> SoftDeleteAsync(Guid campaignId, Guid prospectId, DateTimeOffset deletedAt, CancellationToken cancellationToken);
}
