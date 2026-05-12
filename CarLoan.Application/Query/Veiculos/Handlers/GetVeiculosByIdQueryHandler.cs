using Ardalis.Result;
using CarLoan.Application.Contract.Veiculos;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Application.Query.Usuarios.Request;
using CarLoan.Application.Query.Veiculos.Request;
using CarLoan.Domain.Entities;
using MediatR;
namespace CarLoan.Application.Query.Veiculos.Handlers;

public class GetVeiculosByIdQueryHandler : IRequestHandler<GetVeiculosByIdQuery, Result<VeiculoQueryModel>>
{
    private readonly IVeiculoReadOnlyRepository _service;

    public GetVeiculosByIdQueryHandler(IVeiculoReadOnlyRepository service)
    {
        _service = service;
    }

    public async Task<Result<VeiculoQueryModel>> Handle(GetVeiculosByIdQuery request, CancellationToken cancellationToken)
    {
        var veiculo = await _service.GetByIdAsync(request.VeiculoId);

        if (veiculo == null)
            return Result.NotFound("Veiculo não encontrado");

        return Result.Success(veiculo);


    }
}
