using CarLoan.Application.Command.Clientes.CreateCliente;
using CarLoan.Application.Command.Clientes.DeleteCliente;
using CarLoan.Application.Command.Clientes.UpdateCliente;
using CarLoan.Application.Query.Clientes.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLoan.API.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de clientes.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ClienteController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClienteController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém a listagem completa de clientes.
    /// </summary>
    /// <returns>Lista de clientes cadastrados.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> Get()
    {
        var result = await _mediator.Send(new GetClientesQuery());
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém os detalhes de um cliente específico pelo ID.
    /// </summary>
    /// <param name="id">Identificador único do cliente.</param>
    /// <returns>Dados do cliente solicitado.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetClientesByIdQuery(id));

        if (!result.IsSuccess)
            return NotFound(result.Value);

        return Ok(result);
    }

    /// <summary>
    /// Realiza o cadastro de um novo cliente.
    /// </summary>
    /// <param name="command">Dados para criação do cliente.</param>
    /// <returns>O cliente criado ou erro de validação.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Create([FromBody] CreateClienteCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result.Value);

        return Ok(result);
    }

    /// <summary>
    /// Atualiza as informações de um cliente existente.
    /// </summary>
    /// <param name="id">ID do cliente a ser atualizado.</param>
    /// <param name="command">Novos dados do cliente.</param>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateClienteCommand command)
    {
        if (id != command.Id)
            return BadRequest("Id inconsistente");

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return NotFound(result.Value);

        return Ok(result);
    }

    /// <summary>
    /// Remove um cliente do sistema.
    /// </summary>
    /// <param name="id">ID do cliente a ser excluído.</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteClienteCommand { ClienteId = id });

        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result.Value);
    }
}