using Ardalis.Result;
using CarLoan.Application.Contract.ViewModels;
using MediatR;

namespace CarLoan.Application.Query.Clientes.Request;

public class GetClientesQuery : IRequest<Result<List<ClienteQueryModel>>>
{
    public GetClientesQuery()
    {
    }
}
