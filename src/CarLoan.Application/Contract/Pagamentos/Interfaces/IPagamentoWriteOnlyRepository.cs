using CarLoan.Domain.Entities;

namespace CarLoan.Application.Contract.Pagamentos.Interfaces;
public interface IPagamentoWriteOnlyRepository
{
    Task<int> MakePaymentAsync(int emprestimoId);
}

