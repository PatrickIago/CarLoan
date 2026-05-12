using CarLoan.Application.Command.Usuarios.CreateUsuario;
using CarLoan.Application.Command.Usuarios.DeleteUsuario;
using CarLoan.Application.Command.Usuarios.UpdateUsuario;
using CarLoan.Application.Query.Usuarios.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace CarLoan.API.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de usuários e autenticação.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsuarioController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Realiza a autenticação do usuário.
    /// </summary>
    /// <param name="command">Credenciais de acesso (Email e Senha).</param>
    /// <returns>Token JWT em caso de sucesso.</returns>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginUsuarioCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return Unauthorized(result.Errors);

        return Ok(new { token = result.Value });
    }

    /// <summary>
    /// Cria um novo usuário no sistema.
    /// </summary>
    /// <param name="command">Dados do novo usuário.</param>
    [AllowAnonymous]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateUsuarioCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result.Errors);

        return CreatedAtAction(nameof(GetById), new { id = result.Value }, null);
    }

    /// <summary>
    /// Lista todos os usuários cadastrados.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var result = await _mediator.Send(new GetUsuariosQuery());

        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém um usuário específico pelo ID.
    /// </summary>
    /// <param name="id">Identificador único do usuário.</param>
    [Authorize(Roles = "Admin")]
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetUsuariosByIdQuery(id));

        if (!result.IsSuccess || result.Value == null)
            return NotFound();

        return Ok(result.Value);
    }

    /// <summary>
    /// Atualiza os dados de um usuário existente.
    /// </summary>
    /// <param name="id">ID do usuário a ser atualizado.</param>
    /// <param name="command">Novos dados do usuário.</param>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUsuarioCommand command)
    {
        if (id != command.Id)
            return BadRequest("Id inconsistente");

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(result.Errors);

        return NoContent();
    }

    /// <summary>
    /// Remove um usuário do sistema.
    /// </summary>
    /// <param name="id">ID do usuário a ser removido.</param>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteUsuarioCommand { Id = id });

        if (!result.IsSuccess)
            return NotFound();

        return NoContent();
    }
}