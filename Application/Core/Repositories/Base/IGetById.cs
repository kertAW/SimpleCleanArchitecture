namespace Application.Core.Repositories.Base;

public interface IGetById<TDto> where TDto : Dto
{
    Task<TDto> GetById(Guid id, CancellationToken cancellationToken = default);
}
