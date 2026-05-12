using CarLoan.Application.Command.Pagamento.PayPagamento.MakePayment;
using CarLoan.Application.Contract.Pagamentos.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLoan.API.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de pagamentos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PagamentoController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IPagamentoReadOnlyRepository _repository;

    public PagamentoController(
        IMediator mediator,
        IPagamentoReadOnlyRepository repository)
    {
        _mediator = mediator;
        _repository = repository;
    }

    /// <summary>
    /// Realiza o pagamento de um empréstimo.
    /// </summary>
    /// <param name="command">Dados para pagamento (EmprestimoId).</param>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Pay([FromBody] MakePaymentCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result.Errors);

        return Ok(result.Value); // retorna Id do pagamento
    }

    /// <summary>
    /// Obtém um pagamento pelo ID.
    /// </summary>
    /// <param name="id">ID do pagamento.</param>
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var pagamento = await _repository.GetByIdAsync(id);

        if (pagamento == null)
            return NotFound();

        return Ok(pagamento);
    }

    /// <summary>
    /// Obtém todos os pagamentos de um cliente pelo CPF.
    /// </summary>
    /// <param name="cpf">CPF do cliente.</param>
    [HttpGet("cliente/{cpf}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCpf(string cpf)
    {
        var pagamentos = await _repository.GetByCpfAsync(cpf);

        return Ok(pagamentos);
    }
}