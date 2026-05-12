using Ardalis.Result;
using CarLoan.Application.Contract.Veiculos;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Application.Query.Veiculos.Request;
using MediatR;

namespace CarLoan.Application.Query.Veiculos.Handlers;

public class GetVeiculoQueryHandler : IRequestHandler<GetVeiculosQuery, Result<List<VeiculoQueryModel>>>
{
    private readonly IVeiculoReadOnlyRepository _service;
    public GetVeiculoQueryHandler(IVeiculoReadOnlyRepository service)
    {
        _service = service;
    }
    public async Task<Result<List<VeiculoQueryModel>>> Handle(GetVeiculosQuery request, CancellationToken cancellationToken)
    {
        var veiculos = await _service.GetVeiculosAsync();

        return Result.Success(veiculos);

    }
}
