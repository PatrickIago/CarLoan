using Ardalis.Result;
using CarLoan.Application.Contract.ViewModels;
using MediatR;
namespace CarLoan.Application.Query.Usuarios.Request;
public class GetUsuariosByIdQuery : IRequest<Result<UsuarioQueryModel>>
{
    public GetUsuariosByIdQuery(int usuarioId)
    {
        UsuarioId = usuarioId;
    }

    public int UsuarioId { get; set; }
}
