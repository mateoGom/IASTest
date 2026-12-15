using Brio.Activaciones.Application.Abstractions.Persistence;
using Brio.Activaciones.Domain.Campaigns;
using Brio.Activaciones.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brio.Activaciones.Infrastructure.Persistence;

internal sealed class CampaignRepository : ICampaignRepository
{
    private readonly BrioDbContext dbContext;

    public CampaignRepository(BrioDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<Campaign?> FindByCodeAsync(
        string campaignCode,
        CancellationToken cancellationToken)
    {
        var normalizedCode = campaignCode.Trim().ToUpperInvariant();
        var record = await dbContext.Campaigns
            .AsNoTracking()
            .SingleOrDefaultAsync(campaign => campaign.Code == normalizedCode, cancellationToken);

        return record is null ? null : CampaignMapper.ToDomain(record);
    }

    public Task<bool> IsPromoterAssignedAsync(
        string promoterId,
        Guid campaignId,
        CancellationToken cancellationToken)
    {
        var normalizedPromoterId = promoterId.Trim().ToUpperInvariant();

        return dbContext.CampaignPromoterAssignments
            .AsNoTracking()
            .AnyAsync(
                assignment => assignment.CampaignId == campaignId
                    && assignment.PromoterId == normalizedPromoterId,
                cancellationToken);
    }
}
