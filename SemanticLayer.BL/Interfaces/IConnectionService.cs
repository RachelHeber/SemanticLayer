using SemanticLayer.BL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using SemanticLayer.DAL.Models;

namespace SemanticLayer.BL.Interfaces;

public interface IConnectionService
{
    Task<List<ConnectionDto>> GetAllAsync();
    Task<ConnectionDto?> GetByIdAsync(int id);
    Task<ConnectionDto> CreateAsync(CreateConnectionRequest request);
    // Get the schema for the source database for the given connection id
    Task<List<DatabaseTableInfo>> GetSchemaAsync(int connectionId);
    Task<List<ColumnPreviewDto>?> GetUnifiedColumnsAsync(int connectionId, string schemaName, string tableName);
    Task<ImportResultDto?> ImportSchemaAsync(int connectionId);
    Task<List<TableWithSemanticDto>> GetAllSourceTablesWithSemanticAsync(int connectionId);
}
