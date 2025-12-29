using DomainModel.Core;
using DomainModel.Exceptions;

namespace DomainModel;

public class TaskModel : Domain
{
    private TaskModel(string name, string? description)
    {
        Name = name;
        Description = description;
        IsCompleted = false;
        IsFrozen = false;
    }

    public string Name { get; private set; }
    public string? Description { get; private set; }
    public bool IsCompleted { get; private set; }
    public bool IsFrozen { get; private set; }

    public static TaskModel CreateNew(string name, string? description)
    {
        var @object = new TaskModel(name, description);

        return @object;
    }

    public TaskModel UpdateBaseInformation(string name, string? description)
    {
        Name = name;
        Description = description;

        return this;
    }

    public TaskModel CompleteTask()
    {
        ThrowIfFrozenRuleUnfollowed();

        IsCompleted = true;

        return this;
    }

    public TaskModel UncompleteTask()
    {
        ThrowIfFrozenRuleUnfollowed();

        IsCompleted = false;

        return this;
    }

    public TaskModel FreezeTask()
    {
        IsFrozen = true;

        return this;
    }

    private void ThrowIfFrozenRuleUnfollowed()
    {
        if (IsFrozen)
            throw new DomainException("Статус задачи не может быть изменен, если задача была заморожена");
    }
}
