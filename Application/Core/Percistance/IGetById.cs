namespace Application.Core.Percistance;

public interface IGetById<TDto> where TDto : Dto
{
    Task<TDto> GetById(Guid id, CancellationToken cancellationToken = default);
}
