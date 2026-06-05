using GerenciadorDeTarefas.Application.Model;
using GerenciadorDeTarefas.Communication.Responses;

namespace GerenciadorDeTarefas.Application.Repository;

public static class TasksRepository
{
    public static List<TaskModel> Tasks { get; } = [];

    public static void CreateTask(TaskModel task)
    {
        Tasks.Add(task);
    }

    public static List<TaskModel> GetAllTasks()
    {
        return Tasks;
    }

    public static TaskModel? GetTaskById(Guid id)
    {
        return Tasks.FirstOrDefault(x => x.Id == id);
    }

    public static void UpdateTask(Guid id, TaskModel task)
    {
        var taskInMemory = GetTaskById(id);
        if (taskInMemory is null)
        {
            return;
        }

        taskInMemory.Name = task.Name;
        taskInMemory.Description = task.Description;
        taskInMemory.Priority = task.Priority;
        taskInMemory.Status = task.Status;
        taskInMemory.DueDate = task.DueDate;
    }

    public static void RemoveTask(TaskModel task)
    {
        Tasks.Remove(task);
    }
}
