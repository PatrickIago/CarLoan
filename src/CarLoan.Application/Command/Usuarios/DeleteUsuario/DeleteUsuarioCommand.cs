using Ardalis.Result;
using MediatR;

namespace CarLoan.Application.Command.Usuarios.DeleteUsuario;

public class DeleteUsuarioCommand : IRequest<Result<bool>>
{
    public int Id { get; set; }
}
