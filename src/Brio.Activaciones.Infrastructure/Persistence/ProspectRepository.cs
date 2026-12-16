using Brio.Activaciones.Application.Abstractions;
using Brio.Activaciones.Application.Abstractions.Persistence;
using Brio.Activaciones.Domain.Common;
using Brio.Activaciones.Domain.Prospects;
using Brio.Activaciones.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brio.Activaciones.Infrastructure.Persistence;

internal sealed class ProspectRepository : IProspectRepository
{
    private readonly BrioDbContext dbContext;

    public ProspectRepository(BrioDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<Prospect?> FindByDocumentAsync(
        Guid campaignId,
        DocumentIdentifier document,
        CancellationToken cancellationToken)
    {
        var record = await dbContext.Prospects
            .AsNoTracking()
            .SingleOrDefaultAsync(
                prospect => prospect.CampaignId == campaignId
                    && prospect.DeletedAt == null
                    && prospect.DocumentType == (int)document.Type
                    && prospect.DocumentNumber == document.Number,
                cancellationToken);

        return record is null ? null : ProspectMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<ProspectListEntry>> ListAsync(
        Guid campaignId,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        var rows = await dbContext.Prospects
            .AsNoTracking()
            .Where(prospect => prospect.CampaignId == campaignId && prospect.DeletedAt == null)
            .OrderByDescending(prospect => prospect.RegisteredAt)
            .ThenByDescending(prospect => prospect.Id)
            .Skip(skip)
            .Take(take)
            .Select(prospect => new ProspectListRow(
                prospect.Id,
                prospect.FirstName,
                prospect.LastName,
                prospect.DocumentType,
                prospect.DocumentNumber,
                prospect.PhoneNumber,
                prospect.Email,
                prospect.AuthorizedChannels,
                prospect.GiftDelivered,
                prospect.RegisteredAt))
            .ToListAsync(cancellationToken);

        return rows.Select(row => new ProspectListEntry(
                row.Id,
                row.FirstName,
                row.LastName,
                DocumentIdentifier.Create((DocumentType)row.DocumentType, row.DocumentNumber),
                row.PhoneNumber,
                row.Email,
                ParseChannels(row.AuthorizedChannels),
                row.GiftDelivered,
                row.RegisteredAt))
            .ToArray();
    }

    public async Task<bool> SoftDeleteAsync(Guid campaignId, Guid prospectId, DateTimeOffset deletedAt, CancellationToken cancellationToken)
    {
        var updatedRows = await dbContext.Prospects
            .Where(prospect => prospect.Id == prospectId && prospect.CampaignId == campaignId && prospect.DeletedAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(prospect => prospect.DeletedAt, deletedAt), cancellationToken);

        return updatedRows == 1;
    }

    private static IReadOnlySet<CommunicationChannel> ParseChannels(string channels)
    {
        return channels
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(value => (CommunicationChannel)int.Parse(value))
            .ToHashSet();
    }

    private sealed record ProspectListRow(
        Guid Id,
        string FirstName,
        string LastName,
        int DocumentType,
        string DocumentNumber,
        string PhoneNumber,
        string Email,
        string AuthorizedChannels,
        bool GiftDelivered,
        DateTimeOffset RegisteredAt);
}
