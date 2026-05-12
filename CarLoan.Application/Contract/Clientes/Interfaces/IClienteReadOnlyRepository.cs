using CarLoan.Application.Contract.ViewModels;
namespace CarLoan.Application.Contract.Clientes.Interfaces;

public interface IClienteReadOnlyRepository
{
    Task<List<ClienteQueryModel>> GetClientesAsync();
    Task<ClienteQueryModel?> GetByIdAsync(int id);
}
