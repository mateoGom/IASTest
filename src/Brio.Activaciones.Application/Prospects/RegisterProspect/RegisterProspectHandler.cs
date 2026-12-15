using Brio.Activaciones.Application.Abstractions;
using Brio.Activaciones.Application.Common;
using Brio.Activaciones.Application.Abstractions.Persistence;
using Brio.Activaciones.Domain.Common;
using Brio.Activaciones.Domain.Prospects;

namespace Brio.Activaciones.Application.Prospects.RegisterProspect;

public sealed class RegisterProspectHandler
{
    private readonly ICampaignRepository campaignRepository;
    private readonly IProspectRepository prospectRepository;
    private readonly IRegistrationUnitOfWork unitOfWork;
    private readonly IClock clock;

    public RegisterProspectHandler(
        ICampaignRepository campaignRepository,
        IProspectRepository prospectRepository,
        IRegistrationUnitOfWork unitOfWork,
        IClock clock)
    {
        this.campaignRepository = campaignRepository;
        this.prospectRepository = prospectRepository;
        this.unitOfWork = unitOfWork;
        this.clock = clock;
    }

    public async Task<RegisterProspectResult> HandleAsync(
        RegisterProspectCommand command,
        CancellationToken cancellationToken = default)
    {
        ValidateCommand(command);

        var campaign = await campaignRepository.FindByCodeAsync(
            command.CampaignCode,
            cancellationToken);

        if (campaign is null)
        {
            throw new CampaignNotFoundException(command.CampaignCode);
        }

        if (!await campaignRepository.IsPromoterAssignedAsync(
                command.PromoterId,
                campaign.Id,
                cancellationToken))
        {
            throw new CampaignAccessDeniedException(command.PromoterId, campaign.Code);
        }

        var now = clock.UtcNow;
        if (!campaign.IsActiveAt(now))
        {
            throw new DomainException("Campaign is not active at the registration time.");
        }

        if (!campaign.AcceptsAge(command.BirthDate, DateOnly.FromDateTime(now.DateTime)))
        {
            throw new DomainException("Prospect age is outside the campaign range.");
        }

        if (!string.Equals(campaign.PolicyVersion, command.PolicyVersion, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("The submitted policy version is not the campaign's current version.");
        }

        var document = DocumentIdentifier.Create(command.DocumentType, command.DocumentNumber);
        var existingProspect = await prospectRepository.FindByDocumentAsync(
            campaign.Id,
            document,
            cancellationToken);

        if (existingProspect is not null)
        {
            return new RegisterProspectResult(
                existingProspect.Id,
                GiftDelivered: false,
                AlreadyRegistered: true,
                existingProspect.RegisteredAt);
        }

        var giftDelivered = campaign.TryClaimGift();
        var prospect = Prospect.Register(
            campaign.Id,
            document,
            command.FirstName,
            command.LastName,
            command.BirthDate,
            command.PhoneNumber,
            command.Email,
            command.City,
            command.AuthorizedChannels,
            new PolicyConsent(
                Accepted: true,
                Version: command.PolicyVersion,
                AcceptedAt: now,
                PromoterId: command.PromoterId),
            giftDelivered,
            now);

        await unitOfWork.CommitRegistrationAsync(campaign, prospect, cancellationToken);

        return new RegisterProspectResult(
            prospect.Id,
            giftDelivered,
            AlreadyRegistered: false,
            prospect.RegisteredAt);
    }

    private static void ValidateCommand(RegisterProspectCommand command)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        if (string.IsNullOrWhiteSpace(command.CampaignCode))
        {
            throw new DomainException("Campaign code is required.");
        }

        if (string.IsNullOrWhiteSpace(command.PromoterId))
        {
            throw new DomainException("Promoter identifier is required.");
        }

        if (!command.AcceptsPolicy)
        {
            throw new DomainException("The prospect must accept the data processing policy.");
        }

        if (string.IsNullOrWhiteSpace(command.PolicyVersion))
        {
            throw new DomainException("Policy version is required.");
        }
    }
}
