namespace Brio.Activaciones.Application.Prospects.ListProspects;

public sealed record ListProspectsQuery(
    string CampaignCode,
    string PromoterId,
    int Page = 1,
    int PageSize = 20);
