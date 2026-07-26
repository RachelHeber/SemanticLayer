using Microsoft.AspNetCore.Mvc;
using SemanticLayer.BL.Interfaces;
using SemanticLayer.BL.Models;
using System.Threading.Tasks;

namespace SemanticLayer.API.Controllers;

[ApiController]
[Route("api/connections/{connectionId:int}/semantic-tables/{tableId:int}/columns")]
public class ColumnsController : ControllerBase
{
    private readonly ISemanticService _service;

    public ColumnsController(ISemanticService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int connectionId, int tableId)
    {
        var list = await _service.GetColumnsByTableIdAsync(connectionId, tableId);
        return Ok(list);
    }

    [HttpGet("{columnId:int}")]
    public async Task<IActionResult> GetById(int connectionId, int tableId, int columnId)
    {
        var item = await _service.GetColumnByIdAsync(connectionId, tableId, columnId);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPut("{columnId:int}")]
    public async Task<IActionResult> Update(int connectionId, int tableId, int columnId, [FromBody] UpdateSemanticColumnRequest request)
    {
        if (request == null) return BadRequest();
        var ok = await _service.UpdateColumnAsync(connectionId, tableId, columnId, request);
        if (!ok) return NotFound();
        return Ok();
    }
}
