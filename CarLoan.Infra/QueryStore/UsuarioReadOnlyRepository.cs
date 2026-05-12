using AutoMapper;
using AutoMapper.QueryableExtensions;
using CarLoan.Application.Contract.Usuarios.Interfaces;
using CarLoan.Application.Contract.ViewModels;
using CarLoan.Infra.Context;
using Microsoft.EntityFrameworkCore;

public class UsuarioReadOnlyRepository : IUsuarioReadOnlyRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public UsuarioReadOnlyRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<UsuarioQueryModel>> GetUsuariosAsync()
    {
        return await _context.Usuarios
            .AsNoTracking()
            .ProjectTo<UsuarioQueryModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<UsuarioQueryModel?> GetByIdAsync(int id)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == id)
            .ProjectTo<UsuarioQueryModel>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }
}