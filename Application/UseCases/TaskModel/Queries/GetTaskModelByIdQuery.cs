using Application.DTOs;
using MediatR;

namespace Application.UseCases.TaskModel.Queries;

public record GetTaskModelByIdQuery(Guid Id) : IRequest<TaskModelDto>;
