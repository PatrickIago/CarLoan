using CarLoan.Application.Command.Veiculos.CreateVeiculo;
using CarLoan.Application.Command.Veiculos.DeleteVeiculo;
using CarLoan.Application.Command.Veiculos.UpdateVeiculo;
using CarLoan.Application.Query.Veiculos.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLoan.API.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de veículos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class VeiculoController : ControllerBase
{
    private readonly IMediator _mediator;

    public VeiculoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém a listagem completa de veículos.
    /// </summary>
    /// <returns>Lista de veículos cadastrados.</returns>
    [Authorize]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> Get()
    {
        var result = await _mediator.Send(new GetVeiculosQuery());
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém os detalhes de um veículo específico pelo ID.
    /// </summary>
    /// <param name="id">Identificador único do veículo.</param>
    /// <returns>Dados do veículo solicitado.</returns>
    [Authorize(Roles = "Admin")]
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetVeiculosByIdQuery(id));

        if (!result.IsSuccess)
            return NotFound(result.Value);

        return Ok(result.Value); 
    }

    /// <summary>
    /// Realiza o cadastro de um novo veículo.
    /// </summary>
    /// <param name="command">Dados para criação do veículo.</param>
    /// <returns>O veículo criado ou erro de validação.</returns>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Create([FromBody] CreateVeiculoCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result.Errors);

        return Ok(result);
    }

    /// <summary>
    /// Atualiza as informações de um veículo existente.
    /// </summary>
    /// <param name="id">ID do veículo a ser atualizado.</param>
    /// <param name="command">Novos dados do veículo.</param>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateVeiculoCommand command)
    {
        if (id != command.Id)
            return BadRequest("Id inconsistente");

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return NotFound(result.Errors);

        return Ok(result);
    }

    /// <summary>
    /// Remove um veículo do sistema.
    /// </summary>
    /// <param name="id">ID do veículo a ser excluído.</param>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteVeiculoCommand { Id = id });

        if (!result.IsSuccess)
            return NotFound(result.Errors);

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém os detalhes de um veículo pela placa.
    /// </summary>
    [Authorize]
    [HttpGet("placa/{placa}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByPlaca(string placa)
    {
        var result = await _mediator.Send(new GetVeiculoByPlacaQuery(placa));

        if (!result.IsSuccess)
            return NotFound();

        return Ok(result.Value);
    }
}