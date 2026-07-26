using SemanticLayer.BL.Interfaces;
using SemanticLayer.DAL.Interfaces;
using SemanticLayer.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SemanticLayer.BL.Services;

public class SchemaService : ISchemaService
{
    private readonly ISchemaReader _schemaReader;

    public SchemaService(ISchemaReader schemaReader)
    {
        _schemaReader = schemaReader;
    }

    public async Task<List<DatabaseTableInfo>> GetSchemaAsync(DatabaseConnectionInfo connectionInfo)
    {
        // Business rules could be applied here (filtering, naming conventions, etc.)
        var schema = await _schemaReader.GetDatabaseSchemaAsync(connectionInfo);
        return schema;
    }

}
