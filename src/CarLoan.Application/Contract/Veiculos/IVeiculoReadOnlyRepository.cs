using CarLoan.Application.Contract.ViewModels;
namespace CarLoan.Application.Contract.Veiculos;
public interface IVeiculoReadOnlyRepository
{
    Task<List<VeiculoQueryModel>> GetVeiculosAsync();
    Task<VeiculoQueryModel?> GetByIdAsync(int id);
    Task<VeiculoQueryModel?> GetByPlacaAsync(string placa);

}
