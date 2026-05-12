using AutoMapper;
using AutoMapper.QueryableExtensions;
using CarLoan.Application.Contract.Pagamentos.Interfaces;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CarLoan.Infra.QueryStore;

public class PagamentoReadOnlyRepository : IPagamentoReadOnlyRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public PagamentoReadOnlyRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagamentoQueryModel?> GetByIdAsync(int id)
    {
        return await _context.Pagamentos
            .AsNoTracking()
            .Where(p => p.Id == id)
            .ProjectTo<PagamentoQueryModel>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<List<PagamentoQueryModel>> GetByCpfAsync(string cpf)
    {
        return await _context.Pagamentos
            .AsNoTracking()
            .Where(p => p.Emprestimo.Cliente.Cpf == cpf)
            .ProjectTo<PagamentoQueryModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }
}