using Brio.Activaciones.Application.Abstractions;
using Brio.Activaciones.Application.Abstractions.Persistence;
using Brio.Activaciones.Application.Prospects.RegisterProspect;
using Brio.Activaciones.Domain.Campaigns;
using Brio.Activaciones.Domain.Common;
using Brio.Activaciones.Domain.Prospects;

namespace Brio.Activaciones.UnitTests;

internal static class TestData
{
    public static Campaign CreateCampaign(int giftsClaimed = 0, int giftQuota = 2)
    {
        return Campaign.Create(
            "PDV-27",
            "Quebrada Alta",
            "Point of sale activation",
            new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.FromHours(-5)),
            new DateTimeOffset(2027, 6, 30, 23, 59, 59, TimeSpan.FromHours(-5)),
            18,
            null,
            giftQuota,
            "PTD-2026-03",
            giftsClaimed,
            Guid.Parse("11111111-1111-1111-1111-111111111111"));
    }

    public static RegisterProspectScenario CreateRegistrationScenario(
        Campaign? campaign = null,
        Prospect? existingProspect = null,
        bool promoterAssigned = true)
    {
        var campaignRepository = new FakeCampaignRepository(campaign ?? CreateCampaign())
        {
            PromoterAssigned = promoterAssigned
        };
        var prospectRepository = new FakeProspectRepository(existingProspect);
        var unitOfWork = new FakeRegistrationUnitOfWork();
        var clock = new FixedClock(new DateTimeOffset(2026, 12, 2, 10, 14, 3, TimeSpan.FromHours(-5)));

        return new RegisterProspectScenario(
            campaignRepository,
            prospectRepository,
            unitOfWork,
            clock);
    }

    public static RegisterProspectCommand CreateCommand()
    {
        return new RegisterProspectCommand(
            "PDV-27",
            "PRM-014",
            DocumentType.Cc,
            "1032458871",
            "Julian Andres",
            "Salcedo Rios",
            new DateOnly(1994, 2, 11),
            "3204417788",
            "j.salcedo@correo.com",
            "Bogota",
            new[] { CommunicationChannel.Email, CommunicationChannel.Sms },
            true,
            "PTD-2026-03");
    }
}

internal sealed record RegisterProspectScenario(
    FakeCampaignRepository CampaignRepository,
    FakeProspectRepository ProspectRepository,
    FakeRegistrationUnitOfWork UnitOfWork,
    FixedClock Clock);

internal sealed class FixedClock : IClock
{
    public FixedClock(DateTimeOffset utcNow)
    {
        UtcNow = utcNow;
    }

    public DateTimeOffset UtcNow { get; }
}

internal sealed class FakeCampaignRepository : ICampaignRepository
{
    private readonly Campaign campaign;

    public FakeCampaignRepository(Campaign campaign)
    {
        this.campaign = campaign;
    }

    public bool PromoterAssigned { get; init; } = true;

    public Task<Campaign?> FindByCodeAsync(string campaignCode, CancellationToken cancellationToken) =>
        Task.FromResult<Campaign?>(campaign.Code == campaignCode.Trim().ToUpperInvariant() ? campaign : null);

    public Task<bool> IsPromoterAssignedAsync(
        string promoterId,
        Guid campaignId,
        CancellationToken cancellationToken) =>
        Task.FromResult(PromoterAssigned && campaign.Id == campaignId && promoterId == "PRM-014");
}

internal sealed class FakeProspectRepository : IProspectRepository
{
    private readonly Prospect? existingProspect;

    public FakeProspectRepository(Prospect? existingProspect = null)
    {
        this.existingProspect = existingProspect;
    }

    public IReadOnlyList<ProspectListEntry> Entries { get; set; } = Array.Empty<ProspectListEntry>();

    public Task<Prospect?> FindByDocumentAsync(
        Guid campaignId,
        DocumentIdentifier document,
        CancellationToken cancellationToken) =>
        Task.FromResult(existingProspect);

    public Task<IReadOnlyList<ProspectListEntry>> ListAsync(
        Guid campaignId,
        int skip,
        int take,
        CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ProspectListEntry>>(Entries.Skip(skip).Take(take).ToArray());

    public Task<bool> SoftDeleteAsync(Guid campaignId, Guid prospectId, DateTimeOffset deletedAt, CancellationToken cancellationToken) =>
        Task.FromResult(false);
}

internal sealed class FakeRegistrationUnitOfWork : IRegistrationUnitOfWork
{
    public Campaign? CommittedCampaign { get; private set; }

    public Prospect? CommittedProspect { get; private set; }

    public Task CommitRegistrationAsync(
        Campaign campaign,
        Prospect prospect,
        CancellationToken cancellationToken)
    {
        CommittedCampaign = campaign;
        CommittedProspect = prospect;
        return Task.CompletedTask;
    }
}
