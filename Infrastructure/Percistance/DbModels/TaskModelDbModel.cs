using Infrastructure.Percistance.Core;

namespace Infrastructure.Percistance.DbModels;

internal class TaskModelDbModel : DbModel
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsFrozen { get; set; }
}
