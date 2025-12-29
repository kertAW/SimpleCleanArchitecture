namespace Application.Core;

public interface IUnitOfWork
{
    Task SaveChanesAsync(CancellationToken cancellationToken = default);
}
