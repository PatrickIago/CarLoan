using Ardalis.Result;
using MediatR;

namespace CarLoan.Application.Command.Clientes.UpdateCliente;

public class UpdateClienteCommand : IRequest<Result<bool>>
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }
    public DateTime DataNascimento { get; set; }
    public bool Ativo { get; set; } = true;
}
