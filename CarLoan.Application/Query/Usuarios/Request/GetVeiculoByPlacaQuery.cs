using Ardalis.Result;
using CarLoan.Application.Contract.ViewModels;
using MediatR;

public class GetVeiculoByPlacaQuery : IRequest<Result<VeiculoQueryModel>>
{
    public string Placa { get; set; }

    public GetVeiculoByPlacaQuery(string placa)
    {
        Placa = placa;
    }
}