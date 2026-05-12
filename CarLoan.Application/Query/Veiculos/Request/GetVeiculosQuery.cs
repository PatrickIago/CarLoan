using Ardalis.Result;
using CarLoan.Application.Contract.ViewModels;
using MediatR;

namespace CarLoan.Application.Query.Veiculos.Request;
public class GetVeiculosQuery : IRequest<Result<List<VeiculoQueryModel>>>
{
    public GetVeiculosQuery()
    {
    }
}
