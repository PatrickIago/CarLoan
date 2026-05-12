using CarLoan.Domain.Entities;
namespace CarLoan.Application.Contract.Clientes.Interfaces;

public interface IClienteWriteOnlyRepository
{
    Task<int> CreateAsync(Cliente cliente);
    Task<bool> UpdateAsync(Cliente cliente);
    Task<bool> DeleteAsync(int id);
}
