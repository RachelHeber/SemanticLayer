using Microsoft.AspNetCore.Mvc;
using SemanticLayer.BL.Interfaces;
using SemanticLayer.BL.Models;
using System.Threading.Tasks;

namespace SemanticLayer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MetadataController : ControllerBase
{
    private readonly ISemanticService _service;

    public MetadataController(ISemanticService service)
    {
        _service = service;
    }

    [HttpPost("import")]
    public async Task<IActionResult> Import([FromBody] MetadataImportRequest request)
    {
        if (request == null) return BadRequest();
        var result = await _service.ImportMetadataAsync(request);
        if ((result.MissingTables?.Count ?? 0) > 0 || (result.MissingColumns?.Count ?? 0) > 0)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }
}
