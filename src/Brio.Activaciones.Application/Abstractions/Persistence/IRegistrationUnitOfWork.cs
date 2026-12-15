using Brio.Activaciones.Domain.Campaigns;
using Brio.Activaciones.Domain.Prospects;

namespace Brio.Activaciones.Application.Abstractions.Persistence;

public interface IRegistrationUnitOfWork
{
    Task CommitRegistrationAsync(
        Campaign campaign,
        Prospect prospect,
        CancellationToken cancellationToken);
}
