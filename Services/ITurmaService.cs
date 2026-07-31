using Formatura.Api.DTOs;

namespace Formatura.Api.Services;

public interface ITurmaService
{
    Task<TurmaDetalhesDto?> ObterPorId(int id);

    Task Criar(CriarTurmaDto dto);
}