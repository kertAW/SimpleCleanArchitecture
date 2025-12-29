using Application.DTOs;
using MediatR;

namespace Application.UseCases.TaskModelCases.Queries;

public record GetTaskModelByIdQuery(Guid Id) : IRequest<TaskModelDto>;
