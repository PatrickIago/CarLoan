namespace CarLoan.Application.Contract.Emprestimos.Interfaces;

public interface IEmprestimoReadOnlyRepository
{
    Task<List<EmprestimoQueryModel>> GetEmprestimosAsync();
    Task<EmprestimoQueryModel?> GetByIdAsync(int id);
    Task<List<EmprestimoQueryModel>> GetByCPFAsync(string cpf);
}
