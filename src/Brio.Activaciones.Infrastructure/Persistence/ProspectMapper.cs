using Brio.Activaciones.Domain.Common;
using Brio.Activaciones.Domain.Prospects;
using Brio.Activaciones.Infrastructure.Persistence.Entities;

namespace Brio.Activaciones.Infrastructure.Persistence;

internal static class ProspectMapper
{
    public static Prospect ToDomain(ProspectRecord record)
    {
        var channels = record.AuthorizedChannels
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(value => (CommunicationChannel)int.Parse(value))
            .ToHashSet();

        return Prospect.Register(
            record.CampaignId,
            DocumentIdentifier.Create((DocumentType)record.DocumentType, record.DocumentNumber),
            record.FirstName,
            record.LastName,
            record.BirthDate,
            record.PhoneNumber,
            record.Email,
            record.City,
            channels,
            new PolicyConsent(
                record.PolicyAccepted,
                record.PolicyVersion,
                record.PolicyAcceptedAt,
                record.PromoterId),
            record.GiftDelivered,
            record.RegisteredAt,
            record.Id);
    }

    public static ProspectRecord ToRecord(Prospect prospect)
    {
        return new ProspectRecord
        {
            Id = prospect.Id,
            CampaignId = prospect.CampaignId,
            DocumentType = (int)prospect.Document.Type,
            DocumentNumber = prospect.Document.Number,
            FirstName = prospect.FirstName,
            LastName = prospect.LastName,
            BirthDate = prospect.BirthDate,
            PhoneNumber = prospect.PhoneNumber,
            Email = prospect.Email,
            City = prospect.City,
            AuthorizedChannels = string.Join(",", prospect.AuthorizedChannels.OrderBy(channel => channel).Select(channel => (int)channel)),
            PolicyAccepted = prospect.PolicyConsent.Accepted,
            PolicyVersion = prospect.PolicyConsent.Version,
            PolicyAcceptedAt = prospect.PolicyConsent.AcceptedAt,
            PromoterId = prospect.PolicyConsent.PromoterId,
            GiftDelivered = prospect.GiftDelivered,
            RegisteredAt = prospect.RegisteredAt
        };
    }
}
