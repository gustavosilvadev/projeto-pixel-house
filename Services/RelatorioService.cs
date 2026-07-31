using Formatura.Api.Data;
using Formatura.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Formatura.Api.Services;

public class RelatorioService : IRelatorioService
{
    private readonly AppDbContext _context;

    public RelatorioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task ConsolidarAsync()
    {
        await _context.Database.ExecuteSqlRawAsync(
            "EXEC sp_ConsolidarVendasMensais");
    }

    public async Task<List<RelatorioVendaMensalDto>> ListarAsync()
    {
        return await _context.RelatorioVendasMensais
            .Select(x => new RelatorioVendaMensalDto
            {
                IdEmpresa = x.IdEmpresa,
                MesReferencia = x.MesReferencia,
                RazaoSocial = x.RazaoSocial,
                TotalPedidos = x.TotalPedidos,
                ReceitaTotal = x.ReceitaTotal,
                DataCarga = x.DataCarga
            })
            .ToListAsync();
    }
}