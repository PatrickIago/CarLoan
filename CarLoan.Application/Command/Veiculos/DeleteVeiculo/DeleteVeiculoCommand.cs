using Ardalis.Result;
using MediatR;

namespace CarLoan.Application.Command.Veiculos.DeleteVeiculo;
public class DeleteVeiculoCommand : IRequest<Result<bool>>
{
    public int Id { get; set; }
}
