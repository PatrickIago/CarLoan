using Ardalis.Result;
using CarLoan.Application.Contract.Clientes.Interfaces;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Application.Query.Clientes.Request;
using MediatR;
namespace CarLoan.Application.Query.Clientes.Handlers;

public class GetClientesQueryHandler : IRequestHandler<GetClientesQuery, Result<List<ClienteQueryModel>>>
{
    private readonly IClienteReadOnlyRepository _service;

    public GetClientesQueryHandler(IClienteReadOnlyRepository service)
    {
        _service = service;
    }

    public async Task<Result<List<ClienteQueryModel>>> Handle(GetClientesQuery request, CancellationToken cancellationToken)
    {
        var clientes = await _service.GetClientesAsync();
        return Result.Success(clientes);
    }
}