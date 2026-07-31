using Formatura.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Formatura.Api.Controllers;

[ApiController]
[Route("api/relatorios")]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatorioService _service;

    public RelatoriosController(IRelatorioService service)
    {
        _service = service;
    }

    [HttpPost("consolidar")]
    public async Task<IActionResult> Consolidar()
    {
        await _service.ConsolidarAsync();

        return Ok(new
        {
            mensagem = "Relatório consolidado com sucesso."
        });
    }

    [HttpGet("vendas-mensais")]
    public async Task<IActionResult> Listar()
    {
        var resultado = await _service.ListarAsync();

        return Ok(resultado);
    }
}