using Brio.Activaciones.Domain.Common;

namespace Brio.Activaciones.Domain.Prospects;

public sealed class Prospect
{
    private Prospect(
        Guid id,
        Guid campaignId,
        DocumentIdentifier document,
        string firstName,
        string lastName,
        DateOnly birthDate,
        string phoneNumber,
        string email,
        string city,
        IReadOnlySet<CommunicationChannel> authorizedChannels,
        PolicyConsent policyConsent,
        bool giftDelivered,
        DateTimeOffset registeredAt)
    {
        Id = id;
        CampaignId = campaignId;
        Document = document;
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
        PhoneNumber = phoneNumber;
        Email = email;
        City = city;
        AuthorizedChannels = authorizedChannels;
        PolicyConsent = policyConsent;
        GiftDelivered = giftDelivered;
        RegisteredAt = registeredAt;
    }

    public Guid Id { get; }

    public Guid CampaignId { get; }

    public DocumentIdentifier Document { get; }

    public string FirstName { get; }

    public string LastName { get; }

    public DateOnly BirthDate { get; }

    public string PhoneNumber { get; }

    public string Email { get; }

    public string City { get; }

    public IReadOnlySet<CommunicationChannel> AuthorizedChannels { get; }

    public PolicyConsent PolicyConsent { get; }

    public bool GiftDelivered { get; }

    public DateTimeOffset RegisteredAt { get; }

    public static Prospect Register(
        Guid campaignId,
        DocumentIdentifier document,
        string firstName,
        string lastName,
        DateOnly birthDate,
        string phoneNumber,
        string email,
        string city,
        IEnumerable<CommunicationChannel> authorizedChannels,
        PolicyConsent policyConsent,
        bool giftDelivered,
        DateTimeOffset registeredAt,
        Guid? id = null)
    {
        if (campaignId == Guid.Empty)
        {
            throw new DomainException("Campaign identifier is required.");
        }

        if (document is null)
        {
            throw new DomainException("Prospect document is required.");
        }

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            throw new DomainException("Prospect name is required.");
        }

        if (birthDate > DateOnly.FromDateTime(registeredAt.DateTime))
        {
            throw new DomainException("Prospect birth date cannot be in the future.");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(city))
        {
            throw new DomainException("Prospect contact and city information are required.");
        }

        if (policyConsent is null || !policyConsent.Accepted)
        {
            throw new DomainException("The prospect must accept the data processing policy.");
        }

        if (string.IsNullOrWhiteSpace(policyConsent.Version) || string.IsNullOrWhiteSpace(policyConsent.PromoterId))
        {
            throw new DomainException("Policy version and promoter identifier are required.");
        }

        var channels = authorizedChannels?.ToHashSet() ?? throw new DomainException("Authorized channels are required.");

        return new Prospect(
            id ?? Guid.NewGuid(),
            campaignId,
            document,
            firstName.Trim(),
            lastName.Trim(),
            birthDate,
            phoneNumber.Trim(),
            email.Trim(),
            city.Trim(),
            channels,
            policyConsent,
            giftDelivered,
            registeredAt);
    }
}
