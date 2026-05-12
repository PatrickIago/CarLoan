using CarLoan.Domain.Entities;

namespace CarLoan.Application.Contract.Emprestimos.Interfaces;
public interface IEmprestimoWriteOnlyRepository
{
    Task<int> CreateAsync(
        int clienteId,
        int veiculoId,
        DateTime dataInicio,
        DateTime dataPrevistaDevolucao
    );

    Task<bool> FinalizarAsync(int emprestimoId);
}
