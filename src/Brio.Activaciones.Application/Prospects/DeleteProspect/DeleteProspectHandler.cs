using Brio.Activaciones.Application.Abstractions;
using Brio.Activaciones.Application.Abstractions.Persistence;
using Brio.Activaciones.Application.Common;
using Brio.Activaciones.Domain.Common;

namespace Brio.Activaciones.Application.Prospects.DeleteProspect;

public sealed class DeleteProspectHandler
{
    private readonly ICampaignRepository campaignRepository;
    private readonly IProspectRepository prospectRepository;
    private readonly IClock clock;

    public DeleteProspectHandler(ICampaignRepository campaignRepository, IProspectRepository prospectRepository, IClock clock)
    {
        this.campaignRepository = campaignRepository;
        this.prospectRepository = prospectRepository;
        this.clock = clock;
    }

    public async Task<DeleteProspectResult> HandleAsync(DeleteProspectCommand command, CancellationToken cancellationToken = default)
    {
        if (command is null) throw new ArgumentNullException(nameof(command));
        if (string.IsNullOrWhiteSpace(command.CampaignCode)) throw new DomainException("Campaign code is required.");
        if (string.IsNullOrWhiteSpace(command.PromoterId)) throw new DomainException("Promoter identifier is required.");
        if (command.ProspectId == Guid.Empty) throw new DomainException("Prospect identifier is required.");

        var campaign = await campaignRepository.FindByCodeAsync(command.CampaignCode, cancellationToken);
        if (campaign is null) throw new CampaignNotFoundException(command.CampaignCode);
        if (!await campaignRepository.IsPromoterAssignedAsync(command.PromoterId, campaign.Id, cancellationToken))
            throw new CampaignAccessDeniedException(command.PromoterId, campaign.Code);

        var deleted = await prospectRepository.SoftDeleteAsync(campaign.Id, command.ProspectId, clock.UtcNow, cancellationToken);
        return new DeleteProspectResult(deleted);
    }
}
