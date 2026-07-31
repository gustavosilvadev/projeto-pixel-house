using Formatura.Api.DTOs;

namespace Formatura.Api.Services;

public interface IRelatorioService
{
    Task ConsolidarAsync();

    Task<List<RelatorioVendaMensalDto>> ListarAsync();
}