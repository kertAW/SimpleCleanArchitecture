using Application.Core;

namespace Infrastructure.Percistance.Core;

internal interface IGetById<TDto> where TDto : Dto
{
    Task<TDto> GetById(Guid id, CancellationToken cancellationToken = default);
}
