namespace CarLoan.Application.Contract.Pagamentos.Interfaces;
public interface IPagamentoReadOnlyRepository
{
    Task<PagamentoQueryModel?> GetByIdAsync(int id);
    Task<List<PagamentoQueryModel>> GetByCpfAsync(string cpf);
}
