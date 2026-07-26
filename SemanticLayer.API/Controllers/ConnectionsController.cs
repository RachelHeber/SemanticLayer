using Microsoft.AspNetCore.Mvc;
using SemanticLayer.BL.Interfaces;
using SemanticLayer.BL.Models;
using System.Threading.Tasks;

namespace SemanticLayer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConnectionsController : ControllerBase
{
    private readonly IConnectionService _connectionService;

    public ConnectionsController(IConnectionService connectionService)
    {
        _connectionService = connectionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _connectionService.GetAllAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _connectionService.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateConnectionRequest request)
    {
        if (request == null) return BadRequest();

        try
        {
            var created = await _connectionService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (System.ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:int}/schema")]
    public async Task<IActionResult> GetSchema(int id)
    {
        var schema = await _connectionService.GetSchemaAsync(id);
        if (schema == null) return NotFound();
        return Ok(schema);
    }

    // Deprecated preview endpoint removed. Use GET /api/connections/{connectionId}/tables/{schemaName}/{tableName}/columns for unified columns.

    [HttpPost("{connectionId:int}/schema/import")]
    public async Task<IActionResult> ImportSchema(int connectionId)
    {
        var result = await _connectionService.ImportSchemaAsync(connectionId);
        if (result == null) return NotFound($"Connection {connectionId} not found.");
        return Ok(result);
    }

    [HttpGet("{connectionId:int}/tables")]
    public async Task<IActionResult> GetAllSourceTables(int connectionId)
    {
        var list = await _connectionService.GetAllSourceTablesWithSemanticAsync(connectionId);
        return Ok(list);
    }

    [HttpGet("{connectionId:int}/tables/{schemaName}/{tableName}/columns")]
    public async Task<IActionResult> GetUnifiedColumns(int connectionId, string schemaName, string tableName)
    {
        var cols = await _connectionService.GetUnifiedColumnsAsync(connectionId, schemaName, tableName);
        if (cols == null) return NotFound();
        return Ok(cols);
    }
}
