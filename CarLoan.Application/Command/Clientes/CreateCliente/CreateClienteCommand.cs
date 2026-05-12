using Ardalis.Result;
using MediatR;

namespace CarLoan.Application.Command.Clientes.CreateCliente;

public class CreateClienteCommand : IRequest<Result<int>>
{
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }
    public DateTime DataNascimento { get; set; }
    public bool Ativo { get; set; } = true;
}
