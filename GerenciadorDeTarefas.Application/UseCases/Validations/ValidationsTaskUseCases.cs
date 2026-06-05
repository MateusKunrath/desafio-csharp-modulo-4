using GerenciadorDeTarefas.Application.UseCases.Base;
using GerenciadorDeTarefas.Communication.Enums;
using GerenciadorDeTarefas.Communication.Requests;

namespace GerenciadorDeTarefas.Application.UseCases.Validations;

public class ValidationsTaskUseCases
{
    private static bool NameIsEmptyOrNull(string name)
    {
        return string.IsNullOrEmpty(name);
    }

    private static bool NameIsTooLarge(string name)
    {
        return name.Length > 100;
    }

    private static bool PriorityIsInvalid(int priority)
    {
        return !Enum.IsDefined(typeof(Priority), priority);
    }

    private static bool StatusIsInvalid(int status)
    {
        return !Enum.IsDefined(typeof(Status), status);
    }

    private static bool DueDateIsInvalid(DateTime dueDate)
    {
        return dueDate.Date < DateTime.Today;
    }

    public static Result<T> ObterDadosValidados<T>(RequestTaskJson request)
    {
        var result = new Result<T>();

        if (ValidationsTaskUseCases.NameIsEmptyOrNull(request.Name))
        {
            result.Errors.Add("Name should not be empty or null");
        }

        if (ValidationsTaskUseCases.NameIsTooLarge(request.Name))
        {
            result.Errors.Add("Name should not have more than 100 caracters");
        }

        if (ValidationsTaskUseCases.PriorityIsInvalid((int)request.Priority))
        {
            result.Errors.Add("Priority is invalid.");
        }

        if (ValidationsTaskUseCases.StatusIsInvalid((int)request.Status))
        {
            result.Errors.Add("Status is invalid.");
        }

        if (ValidationsTaskUseCases.DueDateIsInvalid(request.DueDate))
        {
            result.Errors.Add("Due date must not be earlier than today's date.");
        }

        return result;
    }
}
