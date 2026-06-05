using GerenciadorDeTarefas.Application.Repository;
using GerenciadorDeTarefas.Application.UseCases.Base;
using GerenciadorDeTarefas.Communication.Responses;

namespace GerenciadorDeTarefas.Application.UseCases.Tasks.GetAll;

public class GetAllTasksUseCase
{
    public Result<ResponseAllTasksJson> Execute()
    {
        var result = new Result<ResponseAllTasksJson>();

        var tasks = TasksRepository.GetAllTasks();
        List<ResponseShortTaskJson> tasksNormalized = [];

        foreach (var task in tasks)
        {
            tasksNormalized.Add(new ResponseShortTaskJson
            {
                Id = task.Id,
                Name = task.Name,
                Priority = task.Priority,
                Status = task.Status,
                DueDate = task.DueDate,
            });
        }

        if (tasksNormalized.Count == 0)
        {
            return result;
        }

        result.Success = true;
        result.Data = new ResponseAllTasksJson
        {
            Tasks = tasksNormalized
        };

        return result;
    }
}
