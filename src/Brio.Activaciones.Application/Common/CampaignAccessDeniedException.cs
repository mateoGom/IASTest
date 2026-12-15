namespace Brio.Activaciones.Application.Common;

public sealed class CampaignAccessDeniedException : Exception
{
    public CampaignAccessDeniedException(string promoterId, string campaignCode)
        : base($"Promoter '{promoterId}' is not assigned to campaign '{campaignCode}'.")
    {
    }
}
