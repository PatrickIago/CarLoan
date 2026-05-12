using AutoMapper;
using AutoMapper.QueryableExtensions;
using CarLoan.Application.Contract.Emprestimos.Interfaces;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CarLoan.Infra.QueryStore;

public class EmprestimoReadOnlyRepository : IEmprestimoReadOnlyRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public EmprestimoReadOnlyRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<EmprestimoQueryModel>> GetEmprestimosAsync()
    {
        return await _context.Emprestimos
            .AsNoTracking()
            .ProjectTo<EmprestimoQueryModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<EmprestimoQueryModel?> GetByIdAsync(int id)
    {
        return await _context.Emprestimos
            .AsNoTracking()
            .Where(e => e.Id == id)
            .ProjectTo<EmprestimoQueryModel>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<List<EmprestimoQueryModel>> GetByCPFAsync(string cpf)
    {
        return await _context.Emprestimos
            .AsNoTracking()
            .Where(e => e.Cliente.Cpf == cpf)
            .ProjectTo<EmprestimoQueryModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }
}