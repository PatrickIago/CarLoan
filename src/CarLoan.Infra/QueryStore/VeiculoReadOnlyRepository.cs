using AutoMapper;
using AutoMapper.QueryableExtensions;
using CarLoan.Application.Contract.Veiculos;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CarLoan.Infra.QueryStore;

public class VeiculoReadOnlyRepository : IVeiculoReadOnlyRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public VeiculoReadOnlyRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<VeiculoQueryModel>> GetVeiculosAsync()
    {
        return await _context.Veiculos
            .AsNoTracking()
            .Where(v => v.Ativo) 
            .ProjectTo<VeiculoQueryModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<VeiculoQueryModel?> GetByIdAsync(int id)
    {
        return await _context.Veiculos
            .AsNoTracking()
            .Where(v => v.Id == id && v.Ativo)
            .ProjectTo<VeiculoQueryModel>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<VeiculoQueryModel?> GetByPlacaAsync(string placa)
    {
        return await _context.Veiculos
            .AsNoTracking()
            .Where(v => v.Placa == placa && v.Ativo)
            .ProjectTo<VeiculoQueryModel>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }
}