using Ardalis.Result;
using MediatR;

namespace CarLoan.Application.Command.Usuarios.CreateUsuario;

public class CreateUsuarioCommand : IRequest<Result<int>>
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Senha { get; set; }
}
