using GerenciadorDeTarefas.Application.Model;
using GerenciadorDeTarefas.Application.Repository;
using GerenciadorDeTarefas.Application.UseCases.Base;
using GerenciadorDeTarefas.Application.UseCases.Validations;
using GerenciadorDeTarefas.Communication.Requests;
using GerenciadorDeTarefas.Communication.Responses;

namespace GerenciadorDeTarefas.Application.UseCases.Tasks.Update;

public class UpdateTaskUseCase
{
    public Result<ResponseTaskJson> Execute(Guid id, RequestTaskJson request)
    {
        var taskExists = TasksRepository.GetTaskById(id);

        if (taskExists is null)
        {
            var taskNotFoundResult = new Result<ResponseTaskJson>
            {
                Success = false,
                Errors = ["Task not found"]
            };
            return taskNotFoundResult;
        }

        var result = ValidationsTaskUseCases.ObterDadosValidados<ResponseTaskJson>(request);

        if (result.Errors.Count > 0)
        {
            return result;
        }

        var task = new TaskModel
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            Priority = request.Priority,
            Status = request.Status,
            DueDate = request.DueDate,
        };

        TasksRepository.UpdateTask(id, task);

        result.Success = true;
        return result;
    }
}
