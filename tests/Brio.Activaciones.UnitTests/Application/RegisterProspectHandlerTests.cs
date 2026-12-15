using Brio.Activaciones.Application.Common;
using Brio.Activaciones.Application.Prospects.RegisterProspect;
using Brio.Activaciones.Domain.Prospects;
using Xunit;

namespace Brio.Activaciones.UnitTests.Application;

public sealed class RegisterProspectHandlerTests
{
    [Fact]
    public async Task HandleAsync_registers_a_prospect_and_claims_a_gift()
    {
        var scenario = TestData.CreateRegistrationScenario();
        var handler = new RegisterProspectHandler(
            scenario.CampaignRepository,
            scenario.ProspectRepository,
            scenario.UnitOfWork,
            scenario.Clock);

        var result = await handler.HandleAsync(
            TestData.CreateCommand(),
            TestContext.Current.CancellationToken);

        Assert.False(result.AlreadyRegistered);
        Assert.True(result.GiftDelivered);
        Assert.NotNull(scenario.UnitOfWork.CommittedProspect);
        Assert.True(scenario.UnitOfWork.CommittedProspect!.PolicyConsent.Accepted);
        Assert.Equal("PTD-2026-03", scenario.UnitOfWork.CommittedProspect.PolicyConsent.Version);
    }

    [Fact]
    public async Task HandleAsync_returns_duplicate_without_claiming_another_gift()
    {
        var existing = Prospect.Register(
            TestData.CreateCampaign().Id,
            Brio.Activaciones.Domain.Common.DocumentIdentifier.Create(
                Brio.Activaciones.Domain.Common.DocumentType.Cc,
                "1032458871"),
            "Julian",
            "Salcedo",
            new DateOnly(1994, 2, 11),
            "3204417788",
            "j.salcedo@correo.com",
            "Bogota",
            Array.Empty<Brio.Activaciones.Domain.Common.CommunicationChannel>(),
            new Brio.Activaciones.Domain.Prospects.PolicyConsent(
                true,
                "PTD-2026-03",
                new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.FromHours(-5)),
                "PRM-014"),
            true,
            new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.FromHours(-5)));
        var scenario = TestData.CreateRegistrationScenario(existingProspect: existing);
        var handler = new RegisterProspectHandler(
            scenario.CampaignRepository,
            scenario.ProspectRepository,
            scenario.UnitOfWork,
            scenario.Clock);

        var result = await handler.HandleAsync(
            TestData.CreateCommand(),
            TestContext.Current.CancellationToken);

        Assert.True(result.AlreadyRegistered);
        Assert.False(result.GiftDelivered);
        Assert.Null(scenario.UnitOfWork.CommittedProspect);
    }

    [Fact]
    public async Task HandleAsync_rejects_an_unassigned_promoter()
    {
        var scenario = TestData.CreateRegistrationScenario(promoterAssigned: false);
        var handler = new RegisterProspectHandler(
            scenario.CampaignRepository,
            scenario.ProspectRepository,
            scenario.UnitOfWork,
            scenario.Clock);

        var exception = await Assert.ThrowsAsync<CampaignAccessDeniedException>(
            () => handler.HandleAsync(
                TestData.CreateCommand(),
                TestContext.Current.CancellationToken));

        Assert.Contains("not assigned", exception.Message);
    }
}
