using CarLoan.Domain.Entities;
namespace CarLoan.Application.Contract.Veiculos;
public interface IVeiculoWriteOnlyService
{
    Task<int> CreateAsync(Veiculo veiculo);
    Task<bool> UpdateAsync(Veiculo veiculo);
    Task<bool> DeleteAsync(int id);
}
