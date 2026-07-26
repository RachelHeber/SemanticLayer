using Microsoft.AspNetCore.Mvc;
using SemanticLayer.BL.Interfaces;
using SemanticLayer.DAL.Models;
using System.Threading.Tasks;

namespace SemanticLayer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SchemaController : ControllerBase
{
    private readonly ISchemaService _schemaService;

    public SchemaController(ISchemaService schemaService)
    {
        _schemaService = schemaService;
    }

    // Temporary test endpoint to read schema
    [HttpGet("test")]
    public async Task<IActionResult> Test([FromBody] DatabaseConnectionInfo connectionInfo)
    {
        if (connectionInfo == null || string.IsNullOrWhiteSpace(connectionInfo.ConnectionString))
            return BadRequest("Connection information is required.");

        var schema = await _schemaService.GetSchemaAsync(connectionInfo);
        return Ok(schema);
    }
}
