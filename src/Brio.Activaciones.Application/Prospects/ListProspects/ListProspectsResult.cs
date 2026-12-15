using Brio.Activaciones.Domain.Common;

namespace Brio.Activaciones.Application.Prospects.ListProspects;

public sealed record ListProspectsResult(
    CampaignListItem Campaign,
    IReadOnlyList<ProspectListItem> Items,
    PaginationMetadata Pagination);

public sealed record CampaignListItem(
    string Code,
    string Name,
    int MinimumAge,
    int? MaximumAge,
    string PolicyVersion,
    int AvailableGiftCount);

public sealed record ProspectListItem(
    Guid Id,
    string Name,
    string Document,
    string PhoneNumber,
    string Email,
    IReadOnlyList<CommunicationChannel> AuthorizedChannels,
    bool GiftDelivered,
    DateTimeOffset RegisteredAt);

public sealed record PaginationMetadata(
    int Page,
    int PageSize,
    bool HasNextPage);
