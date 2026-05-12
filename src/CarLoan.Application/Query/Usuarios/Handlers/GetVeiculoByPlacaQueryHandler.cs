using Ardalis.Result;
using CarLoan.Application.Contract.Veiculos;
using CarLoan.Application.Contract.ViewModels;
using MediatR;
public class GetVeiculoByPlacaQueryHandler
    : IRequestHandler<GetVeiculoByPlacaQuery, Result<VeiculoQueryModel>>
{
    private readonly IVeiculoReadOnlyRepository _repository;

    public GetVeiculoByPlacaQueryHandler(IVeiculoReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<VeiculoQueryModel>> Handle(
        GetVeiculoByPlacaQuery request,
        CancellationToken cancellationToken)
    {
        var placa = request.Placa.ToUpper().Trim();

        var veiculo = await _repository.GetByPlacaAsync(placa);

        if (veiculo == null)
            return Result.NotFound();

        return Result.Success(veiculo);
    }
}