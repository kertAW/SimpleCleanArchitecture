using MediatR;

namespace Application.UseCases.TaskModelCases.Commands;

public record CreateNewTaskModelCommand(string Name, string? Description = null) : IRequest<Guid>;
