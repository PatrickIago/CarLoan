using Ardalis.Result;
using CarLoan.Application.Contract.ViewModels;
using MediatR;

namespace CarLoan.Application.Query.Veiculos.Request;
public class GetVeiculosByIdQuery : IRequest<Result<VeiculoQueryModel>>
{
    public GetVeiculosByIdQuery(int veiculoId)
    {
        veiculoId = VeiculoId;
    }

    public int VeiculoId { get; set; }
}
