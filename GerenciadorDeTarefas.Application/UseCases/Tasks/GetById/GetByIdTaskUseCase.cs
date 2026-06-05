using GerenciadorDeTarefas.Application.Repository;
using GerenciadorDeTarefas.Application.UseCases.Base;
using GerenciadorDeTarefas.Communication.Responses;

namespace GerenciadorDeTarefas.Application.UseCases.Tasks.GetById;

public class GetByIdTaskUseCase
{
    public Result<ResponseTaskJson> Execute(Guid id)
    {
        var result = new Result<ResponseTaskJson>();

        var task = TasksRepository.GetTaskById(id);

        if (task is null)
        {
            result.Errors.Add("Task not found");
            return result;
        }

        result.Success = true;
        result.Data = new ResponseTaskJson
        {
            Id = task.Id,
            Name = task.Name,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            DueDate = task.DueDate
        };

        return result;
    }
}
