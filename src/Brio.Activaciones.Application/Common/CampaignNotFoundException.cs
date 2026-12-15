namespace Brio.Activaciones.Application.Common;

public sealed class CampaignNotFoundException : Exception
{
    public CampaignNotFoundException(string campaignCode)
        : base($"Campaign '{campaignCode}' was not found.")
    {
    }
}
