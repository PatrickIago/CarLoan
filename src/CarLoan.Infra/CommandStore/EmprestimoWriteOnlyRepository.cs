using CarLoan.Application.Contract.Emprestimos.Interfaces;
using CarLoan.Domain.Entities;
using CarLoan.Domain.Enumerados;
using CarLoan.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CarLoan.Infra.CommandStore;

public class EmprestimoWriteOnlyRepository : IEmprestimoWriteOnlyRepository
{
    private readonly AppDbContext _context;

    public EmprestimoWriteOnlyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateAsync(
        int clienteId,
        int veiculoId,
        DateTime dataInicio,
        DateTime dataPrevistaDevolucao)
    {
        // Valida cliente
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.Id == clienteId && c.Ativo);

        if (cliente == null)
            throw new Exception("Cliente não encontrado");

        // Valida veículo
        var veiculo = await _context.Veiculos
            .FirstOrDefaultAsync(v => v.Id == veiculoId && v.Ativo);

        if (veiculo == null)
            throw new Exception("Veículo não encontrado");

        if (veiculo.Status != StatusVeiculo.Disponivel)
            throw new Exception("Veículo não está disponível");

        // Cliente já tem empréstimo ativo?
        var clienteTemEmprestimo = await _context.Emprestimos
            .AnyAsync(e => e.ClienteId == clienteId &&
                           e.Status == StatusEmprestimo.Ativo);

        if (clienteTemEmprestimo)
            throw new Exception("Cliente já possui empréstimo ativo");

        // Cálculo
        var dias = (dataPrevistaDevolucao - dataInicio).Days;

        if (dias <= 0)
            throw new Exception("Período inválido");

        var valorTotal = dias * veiculo.ValorDiaria;

        var emprestimo = new Emprestimo
        {
            ClienteId = clienteId,
            VeiculoId = veiculoId,
            DataInicio = dataInicio,
            DataPrevistaDevolucao = dataPrevistaDevolucao,
            DuracaoDias = dias,
            ValorDiaria = veiculo.ValorDiaria,
            ValorTotal = valorTotal,
            Status = StatusEmprestimo.Ativo
        };

        // oOupa veículo
        veiculo.Status = StatusVeiculo.Ocupado;

        _context.Emprestimos.Add(emprestimo);
        await _context.SaveChangesAsync();

        return emprestimo.Id;
    }

    public async Task<bool> FinalizarAsync(int emprestimoId)
    {
        var emprestimo = await _context.Emprestimos
            .Include(e => e.Veiculo)
            .FirstOrDefaultAsync(e => e.Id == emprestimoId);

        if (emprestimo == null)
            return false;

        if (emprestimo.Status == StatusEmprestimo.Finalizado)
            throw new Exception("Empréstimo já finalizado");

        var agora = DateTime.UtcNow;

        // Multa por atraso
        /// Valida se passou do prazo, caso sim é aplicado uma multa
        if (emprestimo.DataPrevistaDevolucao < agora)
        {
            var diasAtraso = (int)Math.Ceiling((agora - emprestimo.DataPrevistaDevolucao).TotalDays);

            if (diasAtraso > 0)
            {
                var multa = diasAtraso * (emprestimo.ValorDiaria * 1.5m);
                emprestimo.ValorTotal += multa;
            }
        }

        // Finaliza emprestimo
        emprestimo.Status = StatusEmprestimo.Finalizado;
        emprestimo.DataDevolucao = agora;

        // Veiculo volta a ficar disponivel
        emprestimo.Veiculo.Status = StatusVeiculo.Disponivel;

        await _context.SaveChangesAsync();

        return true;
    }
}