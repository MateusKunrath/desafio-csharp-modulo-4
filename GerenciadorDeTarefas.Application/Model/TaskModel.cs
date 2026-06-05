using GerenciadorDeTarefas.Communication.Enums;

namespace GerenciadorDeTarefas.Application.Model;

public class TaskModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Priority Priority { get; set; }
    public DateTime DueDate { get; set; }
    public Status Status { get; set; }
}
