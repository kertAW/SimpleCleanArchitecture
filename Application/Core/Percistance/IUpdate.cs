using DomainModel.Core;

namespace Application.Core.Percistance;

public interface IUpdate<TDomain> where TDomain : Domain
{
    Task UpdateAsync(TDomain domain, CancellationToken cancellationToken = default);
}
