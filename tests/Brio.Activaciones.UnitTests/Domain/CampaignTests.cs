using Brio.Activaciones.Domain.Common;
using Xunit;

namespace Brio.Activaciones.UnitTests.Domain;

public sealed class CampaignTests
{
    [Fact]
    public void TryClaimGift_returns_false_when_quota_is_exhausted()
    {
        var campaign = TestData.CreateCampaign(giftsClaimed: 1, giftQuota: 1);

        var result = campaign.TryClaimGift();

        Assert.False(result);
        Assert.Equal(0, campaign.AvailableGiftCount);
    }

    [Fact]
    public void AcceptsAge_accepts_the_minimum_age_on_the_birthday()
    {
        var campaign = TestData.CreateCampaign();

        var result = campaign.AcceptsAge(
            new DateOnly(2008, 12, 2),
            new DateOnly(2026, 12, 2));

        Assert.True(result);
    }

    [Fact]
    public void DocumentIdentifier_rejects_an_invalid_document_length()
    {
        var action = () => DocumentIdentifier.Create(DocumentType.Cc, "123");

        Assert.Throws<DomainException>(action);
    }
}
