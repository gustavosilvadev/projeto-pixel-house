using Formatura.Api.DTOs;
using Formatura.Api.Services;
using Microsoft.AspNetCore.Mvc;


namespace Formatura.Api.Controllers;


[ApiController]
[Route("api/turmas")]
public class TurmasController : ControllerBase
{

    private readonly ITurmaService _service;


    public TurmasController(
        ITurmaService service)
    {
        _service = service;
    }



    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {

        var turma = await _service.ObterPorId(id);


        if(turma == null)
        {
            return NotFound();
        }


        return Ok(turma);

    }

    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarTurmaDto dto)
    {

        await _service.Criar(dto);


        return Ok(new
        {
            mensagem = "Turma criada com sucesso"
        });

    }

}