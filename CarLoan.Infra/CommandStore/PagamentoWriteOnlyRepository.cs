using CarLoan.Application.Contract.Pagamentos.Interfaces;
using CarLoan.Domain.Entities;
using CarLoan.Domain.Enumerados;
using CarLoan.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CarLoan.Infra.CommandStore;
public class PagamentoWriteOnlyRepository : IPagamentoWriteOnlyRepository
{
    private readonly AppDbContext _context;

    public PagamentoWriteOnlyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> MakePaymentAsync(int emprestimoId)
    {
        // Procura o emprestimo
        var emprestimo = await _context.Emprestimos
            .FirstOrDefaultAsync(e => e.Id == emprestimoId);

        if (emprestimo == null)
            throw new Exception("Empréstimo não encontrado");

        // Valida se esta finalizado
        if (emprestimo.Status != StatusEmprestimo.Finalizado)
            throw new Exception("Só é possível pagar após a devolução");

        // Valida se ja esta pago
        if (emprestimo.Pago)
            throw new Exception("Empréstimo já está pago");

        // Cria um novo pagamento
        var pagamento = new Pagamento
        {
            EmprestimoId = emprestimo.Id,
            Valor = emprestimo.ValorTotal,
            DataPagamento = DateTime.UtcNow,
            Confirmado = true
        };

        _context.Pagamentos.Add(pagamento);

        // atualiza diretamente o empréstimo
        emprestimo.Pago = true;

        await _context.SaveChangesAsync();

        return pagamento.Id;
    }
}