namespace Brio.Activaciones.Infrastructure.Persistence.Entities;

internal sealed class ProspectRecord
{
    public Guid Id { get; set; }

    public Guid CampaignId { get; set; }

    public int DocumentType { get; set; }

    public string DocumentNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string AuthorizedChannels { get; set; } = string.Empty;

    public bool PolicyAccepted { get; set; }

    public string PolicyVersion { get; set; } = string.Empty;

    public DateTimeOffset PolicyAcceptedAt { get; set; }

    public string PromoterId { get; set; } = string.Empty;

    public bool GiftDelivered { get; set; }

    public DateTimeOffset RegisteredAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }
}
