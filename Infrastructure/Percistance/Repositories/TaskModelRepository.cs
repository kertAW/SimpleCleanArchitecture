using Application.Core.Percistance.Repositories;
using DomainModel;
using Infrastructure.Percistance.DbModels;

namespace Infrastructure.Percistance.Repositories;

internal class TaskModelRepository(DefaultDbContext context) : ITaskModelRepository
{
    public async Task AddAsync(TaskModel taskModel, CancellationToken cancellationToken = default)
    {
        var taskModelDbModel = new TaskModelDbModel
        {
            Id = taskModel.Id,
            Name = taskModel.Name,
            Description = taskModel.Description,
            IsCompleted = taskModel.IsCompleted,
            IsFrozen = taskModel.IsFrozen,
        };

        await context.TaskModels.AddAsync(taskModelDbModel, cancellationToken);
    }

    public async Task UpdateAsync(TaskModel taskModel, CancellationToken cancellationToken = default)
    {
        TaskModelDbModel dbModel = await context.TaskModels.FindAsync(taskModel.Id, cancellationToken)
            ?? throw new Exception("Модель не найдена в БД");

        dbModel.Name = taskModel.Name;
        dbModel.Description = taskModel.Description;
        dbModel.IsFrozen = taskModel.IsFrozen;
        dbModel.IsCompleted = taskModel.IsCompleted;
    }
}
