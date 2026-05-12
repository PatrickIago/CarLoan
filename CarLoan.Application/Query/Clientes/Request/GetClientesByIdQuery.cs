using Ardalis.Result;
using CarLoan.Application.Contract.ViewModels;
using MediatR;

namespace CarLoan.Application.Query.Clientes.Request;

public class GetClientesByIdQuery : IRequest<Result<ClienteQueryModel>>
{
    public GetClientesByIdQuery(int clienteId)
    {
        ClienteId = clienteId;
    }

    public int ClienteId { get; set; }
}
