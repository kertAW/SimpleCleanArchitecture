using DomainModel;

namespace Application.Core.Percistance.Repositories;

public interface ITaskModelRepository : IAdd<TaskModel>, IUpdate<TaskModel>
{
}