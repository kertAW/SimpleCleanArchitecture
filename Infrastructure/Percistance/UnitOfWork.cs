using Application.Core;

namespace Infrastructure.Percistance;

internal sealed class UnitOfWork(DefaultDbContext context) : IUnitOfWork
{
    public Task SaveChanesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
