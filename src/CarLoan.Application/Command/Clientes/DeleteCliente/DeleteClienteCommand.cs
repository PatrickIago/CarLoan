using Ardalis.Result;
using MediatR;

namespace CarLoan.Application.Command.Clientes.DeleteCliente;

public class DeleteClienteCommand : IRequest<Result<bool>>
{
    public int ClienteId { get; set; }
}
