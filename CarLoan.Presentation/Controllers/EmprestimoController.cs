using CarLoan.Application.Command.Emprestimos.CreateEmprestimo;
using CarLoan.Application.Command.Emprestimos.FinishEmprestimo;
using CarLoan.Application.Query.Emprestimos.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLoan.API.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de empréstimos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EmprestimoController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmprestimoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtém a listagem completa de empréstimos.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var result = await _mediator.Send(new GetEmprestimoQuery());
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém os detalhes de um empréstimo pelo ID.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetEmprestimoByIdQuery(id));

        if (!result.IsSuccess || result.Value == null)
            return NotFound();

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta empréstimos pelo CPF do cliente.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("cpf/{cpf}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByCpf(string cpf)
    {
        var result = await _mediator.Send(new GetEmprestimoByCpfQuery(cpf));

        if (!result.IsSuccess || result.Value == null)
            return NotFound(result.Errors);

        return Ok(result.Value);
    }

    /// <summary>
    /// Realiza um novo empréstimo.
    /// </summary>
    [Authorize(Roles = "User")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateEmprestimoCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result.Errors);

        return CreatedAtAction(nameof(GetById), new { id = result.Value }, null);
    }

    /// <summary>
    /// Finaliza um empréstimo (devolução do veículo).
    /// </summary>
    ///     [Authorize(Roles = "Admin")]
    [HttpPost("finalizar/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Finalizar(int id)
    {
        var result = await _mediator.Send(new FinishEmprestimoCommand { Id = id });

        if (!result.IsSuccess)
            return NotFound(result.Errors);

        return Ok("Empréstimo finalizado com sucesso");
    }
}