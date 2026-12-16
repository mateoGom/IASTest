using System.Data;
using Brio.Activaciones.Application.Abstractions.Persistence;
using Brio.Activaciones.Application.Common;
using Brio.Activaciones.Domain.Campaigns;
using Brio.Activaciones.Domain.Prospects;
using Microsoft.EntityFrameworkCore;

namespace Brio.Activaciones.Infrastructure.Persistence;

internal sealed class RegistrationUnitOfWork : IRegistrationUnitOfWork
{
    private readonly BrioDbContext dbContext;

    public RegistrationUnitOfWork(BrioDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task CommitRegistrationAsync(
        Campaign campaign,
        Prospect prospect,
        CancellationToken cancellationToken)
    {
        try
        {
            var executionStrategy = dbContext.Database.CreateExecutionStrategy();

            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await dbContext.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    cancellationToken);

                var originalGiftsClaimed = campaign.GiftsClaimed - (prospect.GiftDelivered ? 1 : 0);
                var campaignUpdate = dbContext.Campaigns
                    .Where(storedCampaign => storedCampaign.Id == campaign.Id
                        && storedCampaign.GiftsClaimed == originalGiftsClaimed);

                if (prospect.GiftDelivered)
                {
                    campaignUpdate = campaignUpdate.Where(
                        storedCampaign => storedCampaign.GiftsClaimed < storedCampaign.GiftQuota);
                }

                var updatedRows = await campaignUpdate.ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        storedCampaign => storedCampaign.GiftsClaimed,
                        campaign.GiftsClaimed),
                    cancellationToken);

                if (updatedRows != 1)
                {
                    throw new PersistenceConcurrencyException(
                        "The campaign changed while the registration was being committed.");
                }

                dbContext.Prospects.Add(ProspectMapper.ToRecord(prospect));
                await dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            });
        }
        catch (DbUpdateException exception)
        {
            throw new PersistenceConcurrencyException(
                "The registration could not be committed because the prospect already exists or the campaign changed.",
                exception);
        }
    }
}
