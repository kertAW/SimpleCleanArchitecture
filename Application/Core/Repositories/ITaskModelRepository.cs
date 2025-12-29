using Application.Core.Repositories.Base;
using Application.DTOs;

namespace Application.Core.Repositories
{
    public interface ITaskModelRepository : IGetById<TaskModelDto>
    {
    }
}