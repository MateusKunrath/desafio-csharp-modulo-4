using GerenciadorDeTarefas.Application.UseCases.Tasks.Create;
using GerenciadorDeTarefas.Application.UseCases.Tasks.Delete;
using GerenciadorDeTarefas.Application.UseCases.Tasks.GetAll;
using GerenciadorDeTarefas.Application.UseCases.Tasks.GetById;
using GerenciadorDeTarefas.Application.UseCases.Tasks.Update;
using GerenciadorDeTarefas.Communication.Requests;
using GerenciadorDeTarefas.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorDeTarefas.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseCreateTaskJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] RequestTaskJson request)
    {
        var response = new CreateTaskUseCase().Execute(request);

        if (!response.Success)
        {
            return BadRequest(new ResponseErrorsJson
            {
                Errors = response.Errors
            });
        }

        return Created(string.Empty, response.Data);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResponseAllTasksJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult GetAll()
    {
        var response = new GetAllTasksUseCase().Execute();

        if (!response.Success)
        {
            return NoContent();
        }

        return Ok(response.Data);
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
    public IActionResult GetById([FromRoute] Guid id)
    {
        var response = new GetByIdTaskUseCase().Execute(id);

        if (!response.Success)
        {
            return NotFound(new ResponseErrorsJson
            {
                Errors = response.Errors
            });
        }

        return Ok(response.Data);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
    public IActionResult Update([FromRoute] Guid id, [FromBody] RequestTaskJson task)
    {
        var response = new UpdateTaskUseCase().Execute(id, task);

        if (!response.Success)
        {
            return BadRequest(response.Errors);
        }

        return NoContent();
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
    public IActionResult Delete(Guid id)
    {
        var response = new DeleteTaskUseCase().Execute(id);

        if (!response.Success)
        {
            return NotFound();
        }

        return NoContent();
    }
}
