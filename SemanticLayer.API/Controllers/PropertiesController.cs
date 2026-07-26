using Microsoft.AspNetCore.Mvc;
using SemanticLayer.BL.Interfaces;
using SemanticLayer.BL.Models;
using System.Threading.Tasks;

namespace SemanticLayer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly ISemanticService _service;

    public PropertiesController(ISemanticService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string entityType, [FromQuery] int entityId)
    {
        if (string.IsNullOrWhiteSpace(entityType)) return BadRequest("entityType is required");
        var list = await _service.GetPropertiesAsync(entityType, entityId);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetPropertyByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePropertyRequest request)
    {
        if (request == null) return BadRequest();
        try
        {
            var created = await _service.AddPropertyAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (System.ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePropertyRequest request)
    {
        if (request == null) return BadRequest();
        var ok = await _service.UpdatePropertyAsync(id, request);
        if (!ok) return NotFound();
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _service.DeletePropertyAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }
}
