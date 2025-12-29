using Application.Core;

namespace Application.DTOs;

public class TaskModelDto : Dto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsFrozen { get; set; }
}
