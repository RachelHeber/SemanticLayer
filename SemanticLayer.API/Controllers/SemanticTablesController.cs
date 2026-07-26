using Microsoft.AspNetCore.Mvc;
using SemanticLayer.BL.Interfaces;
using SemanticLayer.BL.Models;
using System.Threading.Tasks;

namespace SemanticLayer.API.Controllers;

[ApiController]
[Route("api/connections/{connectionId:int}/semantic-tables")]
public class SemanticTablesController : ControllerBase
{
    private readonly ISemanticService _service;

    public SemanticTablesController(ISemanticService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int connectionId)
    {
        var list = await _service.GetAllTablesAsync(connectionId);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int connectionId, int id)
    {
        var item = await _service.GetTableByIdAsync(connectionId, id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int connectionId, int id, [FromBody] UpdateSemanticTableRequest request)
    {
        if (request == null) return BadRequest();
        var ok = await _service.UpdateTableAsync(connectionId, id, request);
        if (!ok) return NotFound();
        return Ok();
    }
}
