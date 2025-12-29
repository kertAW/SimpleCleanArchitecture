using DomainModel.Core;

namespace Application.Core.Percistance;

public interface IAdd<TDomain> where TDomain : Domain
{
    Task AddAsync(TDomain entity, CancellationToken cancellationToken = default);
}
