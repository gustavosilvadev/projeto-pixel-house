using Microsoft.AspNetCore.Mvc;

namespace Formatura.Api.Controllers;


[ApiController]
[Route("api/teste")]
public class TesteController : ControllerBase
{

    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Controller funcionando");
    }

}
