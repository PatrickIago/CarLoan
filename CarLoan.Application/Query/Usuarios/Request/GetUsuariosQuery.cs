using Ardalis.Result;
using CarLoan.Application.Contract.ViewModels;
using MediatR;
namespace CarLoan.Application.Query.Usuarios.Request;

public class GetUsuariosQuery : IRequest<Result<List<UsuarioQueryModel>>>
{
    public GetUsuariosQuery()
    {
    }
}
