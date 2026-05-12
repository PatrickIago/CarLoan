using AutoMapper;
using AutoMapper.QueryableExtensions;
using CarLoan.Application.Contract.Clientes.Interfaces;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CarLoan.Infra.QueryStore;

public class ClienteReadOnlyRepository : IClienteReadOnlyRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public ClienteReadOnlyRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ClienteQueryModel>> GetClientesAsync()
    {
        return await _context.Clientes
            .AsNoTracking()
            .ProjectTo<ClienteQueryModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<ClienteQueryModel?> GetByIdAsync(int id)
    {
        return await _context.Clientes
            .AsNoTracking()
            .Where(c => c.Id == id)
            .ProjectTo<ClienteQueryModel>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }
}