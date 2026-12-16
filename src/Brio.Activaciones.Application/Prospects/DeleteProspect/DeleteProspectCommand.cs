namespace Brio.Activaciones.Application.Prospects.DeleteProspect;

public sealed record DeleteProspectCommand(string CampaignCode, string PromoterId, Guid ProspectId);
