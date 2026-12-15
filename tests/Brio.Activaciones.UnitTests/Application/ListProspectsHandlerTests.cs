using Brio.Activaciones.Application.Abstractions;
using Brio.Activaciones.Application.Prospects.ListProspects;
using Brio.Activaciones.Domain.Common;
using Xunit;

namespace Brio.Activaciones.UnitTests.Application;

public sealed class ListProspectsHandlerTests
{
    [Fact]
    public async Task HandleAsync_masks_personal_data_and_reports_next_page()
    {
        var scenario = TestData.CreateRegistrationScenario();
        scenario.ProspectRepository.Entries = new[]
        {
            new ProspectListEntry(
                Guid.NewGuid(),
                "Julian Andres",
                "Salcedo Rios",
                DocumentIdentifier.Create(DocumentType.Cc, "1032458871"),
                "3204417788",
                "j.salcedo@correo.com",
                new HashSet<CommunicationChannel> { CommunicationChannel.Email, CommunicationChannel.Sms },
                true,
                scenario.Clock.UtcNow),
            new ProspectListEntry(
                Guid.NewGuid(),
                "Mariana",
                "Ortega",
                DocumentIdentifier.Create(DocumentType.Ce, "845221"),
                "3016652210",
                "mbortega@correo.com",
                new HashSet<CommunicationChannel>(),
                true,
                scenario.Clock.UtcNow.AddMinutes(-1))
        };
        var handler = new ListProspectsHandler(
            scenario.CampaignRepository,
            scenario.ProspectRepository);

        var result = await handler.HandleAsync(
            new ListProspectsQuery("PDV-27", "PRM-014", Page: 1, PageSize: 1),
            TestContext.Current.CancellationToken);

        var item = Assert.Single(result.Items);
        Assert.Equal("Julian Andres S.", item.Name);
        Assert.Equal("CC ••••••8871", item.Document);
        Assert.Equal("•••••••788", item.PhoneNumber);
        Assert.Equal("j•••@correo.com", item.Email);
        Assert.True(result.Pagination.HasNextPage);
    }

    [Fact]
    public async Task HandleAsync_rejects_page_sizes_above_the_contract_limit()
    {
        var scenario = TestData.CreateRegistrationScenario();
        var handler = new ListProspectsHandler(
            scenario.CampaignRepository,
            scenario.ProspectRepository);

        await Assert.ThrowsAsync<DomainException>(() => handler.HandleAsync(
            new ListProspectsQuery("PDV-27", "PRM-014", PageSize: 51),
            TestContext.Current.CancellationToken));
    }
}
