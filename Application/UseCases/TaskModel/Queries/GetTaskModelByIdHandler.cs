using Application.Core.Repositories;
using Application.DTOs;
using MediatR;

namespace Application.UseCases.TaskModel.Queries;

internal class GetTaskModelByIdHandler(ITaskModelRepository taskModelRepository) : IRequestHandler<GetTaskModelByIdQuery, TaskModelDto>
{
    public async Task<TaskModelDto> Handle(GetTaskModelByIdQuery request, CancellationToken cancellationToken)
    {
        TaskModelDto taskDto = await taskModelRepository.GetById(request.Id);

        return taskDto;
    }
}
