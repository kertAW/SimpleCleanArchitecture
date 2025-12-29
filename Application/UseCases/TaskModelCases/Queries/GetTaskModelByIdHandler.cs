using Application.Core.Percistance.ReadServices;
using Application.DTOs;
using MediatR;

namespace Application.UseCases.TaskModelCases.Queries;

internal class GetTaskModelByIdHandler(ITaskModelReadService taskModelReadService) : IRequestHandler<GetTaskModelByIdQuery, TaskModelDto>
{
    public async Task<TaskModelDto> Handle(GetTaskModelByIdQuery request, CancellationToken cancellationToken)
    {
        TaskModelDto taskDto = await taskModelReadService.GetById(request.Id);

        return taskDto;
    }
}
