using Brio.Activaciones.Domain.Common;

namespace Brio.Activaciones.Application.Prospects.RegisterProspect;

public sealed record RegisterProspectCommand(
    string CampaignCode,
    string PromoterId,
    DocumentType DocumentType,
    string DocumentNumber,
    string FirstName,
    string LastName,
    DateOnly BirthDate,
    string PhoneNumber,
    string Email,
    string City,
    IReadOnlyCollection<CommunicationChannel> AuthorizedChannels,
    bool AcceptsPolicy,
    string PolicyVersion);
