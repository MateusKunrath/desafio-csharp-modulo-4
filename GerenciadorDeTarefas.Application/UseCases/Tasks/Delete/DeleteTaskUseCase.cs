using GerenciadorDeTarefas.Application.Repository;
using GerenciadorDeTarefas.Application.UseCases.Base;
using GerenciadorDeTarefas.Communication.Responses;

namespace GerenciadorDeTarefas.Application.UseCases.Tasks.Delete;

public class DeleteTaskUseCase
{
    public Result<ResponseTaskJson> Execute(Guid id)
    {
        var result = new Result<ResponseTaskJson>();

        var taskExists = TasksRepository.GetTaskById(id);

        if (taskExists is null)
        {
            result.Errors.Add("Task not found");
            return result;
        }

        TasksRepository.RemoveTask(taskExists);
        result.Success = true;
        return result;
    }
}
