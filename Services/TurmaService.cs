using Formatura.Api.Data;
using Formatura.Api.DTOs;
using Formatura.Api.Models;
using Microsoft.EntityFrameworkCore;


namespace Formatura.Api.Services;


public class TurmaService : ITurmaService
{

    private readonly AppDbContext _context;


    public TurmaService(AppDbContext context)
    {
        _context = context;
    }



    public async Task<TurmaDetalhesDto?> ObterPorId(int id)
    {

        var turma = await _context.Turmas
            .Where(t => t.IdTurma == id)
            .Select(t => new TurmaDetalhesDto
            {
                IdTurma = t.IdTurma,

                NomeTurma = t.NomeTurma,

                AnoFormatura = t.AnoFormatura,

                Status = t.Status,


                TotalPedidosAprovados = t.Pedidos
                    .Count(p => p.Status == "APROVADO"),


                ReceitaTotal = t.Pedidos
                    .Where(p => p.Status == "APROVADO")
                    .Sum(p => p.Valor)

            })
            .FirstOrDefaultAsync();


        return turma;

    }

    public async Task Criar(CriarTurmaDto dto)
    {

        var turma = new Turma
        {
            IdEmpresa = dto.IdEmpresa,

            NomeTurma = dto.NomeTurma,

            AnoFormatura = dto.AnoFormatura,

            Status = "ATIVA"
        };


        await _context.Turmas.AddAsync(turma);

        await _context.SaveChangesAsync();

    }

}