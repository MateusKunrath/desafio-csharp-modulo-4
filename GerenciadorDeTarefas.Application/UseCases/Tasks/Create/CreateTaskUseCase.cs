using GerenciadorDeTarefas.Application.Model;
using GerenciadorDeTarefas.Application.Repository;
using GerenciadorDeTarefas.Application.UseCases.Base;
using GerenciadorDeTarefas.Application.UseCases.Validations;
using GerenciadorDeTarefas.Communication.Requests;
using GerenciadorDeTarefas.Communication.Responses;

namespace GerenciadorDeTarefas.Application.UseCases.Tasks.Create;

public class CreateTaskUseCase
{
    public Result<ResponseCreateTaskJson> Execute(RequestTaskJson request)
    {
        var result = ValidationsTaskUseCases.ObterDadosValidados<ResponseCreateTaskJson>(request);

        if (result.Errors.Count > 0)
        {
            return result;
        }

        var task = new TaskModel
        {
            Name = request.Name,
            Description = request.Description,
            Priority = request.Priority,
            Status = request.Status,
            DueDate = request.DueDate,
        };

        TasksRepository.CreateTask(task);

        result.Success = true;
        result.Data = new ResponseCreateTaskJson
        {
            Id = task.Id
        };

        return result;
    }
}
