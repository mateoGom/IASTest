using Brio.Activaciones.Application.Abstractions;
using Brio.Activaciones.Application.Abstractions.Persistence;
using Brio.Activaciones.Application.Common;
using Brio.Activaciones.Domain.Common;

namespace Brio.Activaciones.Application.Prospects.ListProspects;

public sealed class ListProspectsHandler
{
    public const int MaximumPageSize = 50;

    private readonly ICampaignRepository campaignRepository;
    private readonly IProspectRepository prospectRepository;

    public ListProspectsHandler(
        ICampaignRepository campaignRepository,
        IProspectRepository prospectRepository)
    {
        this.campaignRepository = campaignRepository;
        this.prospectRepository = prospectRepository;
    }

    public async Task<ListProspectsResult> HandleAsync(
        ListProspectsQuery query,
        CancellationToken cancellationToken = default)
    {
        ValidateQuery(query);

        var campaign = await campaignRepository.FindByCodeAsync(
            query.CampaignCode,
            cancellationToken);

        if (campaign is null)
        {
            throw new CampaignNotFoundException(query.CampaignCode);
        }

        if (!await campaignRepository.IsPromoterAssignedAsync(
                query.PromoterId,
                campaign.Id,
                cancellationToken))
        {
            throw new CampaignAccessDeniedException(query.PromoterId, campaign.Code);
        }

        var skip = checked((query.Page - 1) * query.PageSize);
        var entries = await prospectRepository.ListAsync(
            campaign.Id,
            skip,
            query.PageSize + 1,
            cancellationToken);

        var hasNextPage = entries.Count > query.PageSize;
        var pageEntries = entries.Take(query.PageSize);

        return new ListProspectsResult(
            new CampaignListItem(
                campaign.Code,
                campaign.Name,
                campaign.MinimumAge,
                campaign.MaximumAge,
                campaign.PolicyVersion,
                campaign.AvailableGiftCount),
            pageEntries.Select(MapEntry).ToArray(),
            new PaginationMetadata(query.Page, query.PageSize, hasNextPage));
    }

    private static ProspectListItem MapEntry(ProspectListEntry entry)
    {
        return new ProspectListItem(
            entry.Id,
            MaskName(entry.FirstName, entry.LastName),
            MaskDocument(entry.Document),
            MaskPhoneNumber(entry.PhoneNumber),
            MaskEmail(entry.Email),
            entry.AuthorizedChannels.OrderBy(channel => channel).ToArray(),
            entry.GiftDelivered,
            entry.RegisteredAt);
    }

    private static string MaskName(string firstName, string lastName)
    {
        var trimmedFirstName = firstName.Trim();
        var trimmedLastName = lastName.Trim();
        var lastNameInitial = trimmedLastName.Length == 0 ? string.Empty : $" {trimmedLastName[0]}.";

        return $"{trimmedFirstName}{lastNameInitial}";
    }

    private static string MaskDocument(DocumentIdentifier document)
    {
        var visibleDigits = Math.Min(4, document.Number.Length);
        var maskedLength = document.Number.Length - visibleDigits;
        var suffix = document.Number[^visibleDigits..];

        return $"{document.Type.ToString().ToUpperInvariant()} {new string('\u2022', maskedLength)}{suffix}";
    }

    private static string MaskPhoneNumber(string phoneNumber)
    {
        var normalizedPhone = phoneNumber.Trim();
        var visibleDigits = Math.Min(3, normalizedPhone.Length);
        var maskedLength = normalizedPhone.Length - visibleDigits;
        var suffix = normalizedPhone[^visibleDigits..];

        return $"{new string('\u2022', maskedLength)}{suffix}";
    }

    private static string MaskEmail(string email)
    {
        var normalizedEmail = email.Trim();
        var separatorIndex = normalizedEmail.IndexOf('@');

        if (separatorIndex <= 0 || separatorIndex == normalizedEmail.Length - 1)
        {
            return new string('\u2022', 3);
        }

        return $"{normalizedEmail[0]}{new string('\u2022', 3)}{normalizedEmail[separatorIndex..]}";
    }

    private static void ValidateQuery(ListProspectsQuery query)
    {
        if (query is null)
        {
            throw new ArgumentNullException(nameof(query));
        }

        if (string.IsNullOrWhiteSpace(query.CampaignCode))
        {
            throw new DomainException("Campaign code is required.");
        }

        if (string.IsNullOrWhiteSpace(query.PromoterId))
        {
            throw new DomainException("Promoter identifier is required.");
        }

        if (query.Page < 1)
        {
            throw new DomainException("Page must be greater than zero.");
        }

        if (query.PageSize < 1 || query.PageSize > MaximumPageSize)
        {
            throw new DomainException($"Page size must be between 1 and {MaximumPageSize}.");
        }
    }
}
