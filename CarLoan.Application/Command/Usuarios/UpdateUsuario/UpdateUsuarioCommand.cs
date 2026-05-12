using Ardalis.Result;
using MediatR;
namespace CarLoan.Application.Command.Usuarios.UpdateUsuario;

public class UpdateUsuarioCommand : IRequest<Result<bool>>
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }

    // opcional 
    public string? Senha { get; set; }
}