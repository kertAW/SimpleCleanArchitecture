using Application.Core.Repositories;
using Application.DTOs;
using Infrastructure.Percistance.Core;
using Infrastructure.Percistance.DbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Percistance.Repositories;

internal class TaskModelRepository(IServiceProvider serviceProvider) : ITaskModelRepository
{
    public async Task<TaskModelDto> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        using var defaultDbContext = serviceProvider.GetRequiredService<DefaultDbContext>();

        TaskModelDbModel taskDbModel = await defaultDbContext.TaskModels.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new Exception("Информация о сущности не найдена");

        var taskModelDto = new TaskModelDto()
        {
            Id = id,
            Name = taskDbModel.Name,
            Description = taskDbModel.Description,
            IsCompleted = taskDbModel.IsCompleted,
            IsFrozen = taskDbModel.IsFrozen
        };

        return taskModelDto;
    }
}
