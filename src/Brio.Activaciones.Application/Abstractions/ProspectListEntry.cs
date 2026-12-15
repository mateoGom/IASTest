using Brio.Activaciones.Domain.Common;

namespace Brio.Activaciones.Application.Abstractions;

public sealed record ProspectListEntry(
    Guid Id,
    string FirstName,
    string LastName,
    DocumentIdentifier Document,
    string PhoneNumber,
    string Email,
    IReadOnlySet<CommunicationChannel> AuthorizedChannels,
    bool GiftDelivered,
    DateTimeOffset RegisteredAt);
