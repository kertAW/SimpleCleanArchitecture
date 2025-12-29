using Application.Core;
using Application.Core.Percistance.Repositories;
using DomainModel;
using MediatR;

namespace Application.UseCases.TaskModelCases.Commands;

internal class CreateNewTaskModelHandler(ITaskModelRepository taskModelRepository, IUnitOfWork unitOfWork) : IRequestHandler<CreateNewTaskModelCommand, Guid>
{
    public async Task<Guid> Handle(CreateNewTaskModelCommand request, CancellationToken cancellationToken)
    {
        TaskModel taskModel = TaskModel.CreateNew(request.Name, request.Description);

        await taskModelRepository.AddAsync(taskModel);

        await unitOfWork.SaveChanesAsync(cancellationToken);

        return taskModel.Id;
    }
}
