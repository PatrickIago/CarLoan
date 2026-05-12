using Ardalis.Result;
using CarLoan.Application.Contract.Clientes.Interfaces;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Application.Query.Clientes.Request;
using MediatR;
namespace CarLoan.Application.Query.Clientes.Handlers;

public class GetClientesByIdQueryHandler : IRequestHandler<GetClientesByIdQuery, Result<ClienteQueryModel>>
{
    private readonly IClienteReadOnlyRepository _service;

    public GetClientesByIdQueryHandler(IClienteReadOnlyRepository service)
    {
        _service = service;
    }


    public async Task<Result<ClienteQueryModel>> Handle(GetClientesByIdQuery request, CancellationToken cancellationToken)
    {
        var cliente = await _service.GetByIdAsync(request.ClienteId);

        return Result.Success(cliente);
    }
}
