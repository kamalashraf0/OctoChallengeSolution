using Microsoft.AspNetCore.Mvc;
using OctoChallenge.Models;
using OctoChallenge.Services;

namespace OctoChallenge.Controllers;

[ApiController]
[Route("[controller]")]
public class ProgramsController : ControllerBase
{
    private readonly ProgramService _service;

    public ProgramsController(ProgramService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult CreateProgram([FromBody] Node root)
    {
        var id = _service.CreateProgram(root);

        return Ok(new { Id = id, Program = root });
    }

    [HttpGet("{id}")]
    public IActionResult GetProgram(Guid id)
    {
        var program = _service.GetProgram(id);

        if (program == null) return NotFound();

        return Ok(program);
    }

    [HttpPost("{id}/validate")]
    public IActionResult ValidateProgram(Guid id)
    {
        var program = _service.GetProgram(id);

        if (program == null) return NotFound();

        var result = _service.ValidateProgram(id);

        return Ok(result);
    }
}