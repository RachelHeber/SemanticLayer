using SemanticLayer.BL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SemanticLayer.BL.Interfaces;

public interface ISemanticService
{
    // Semantic Tables (scoped by ConnectionId)
    Task<List<SemanticTableDto>> GetAllTablesAsync(int connectionId);
    Task<SemanticTableDto?> GetTableByIdAsync(int connectionId, int id);
    Task<bool> UpdateTableAsync(int connectionId, int id, UpdateSemanticTableRequest request);

    // Semantic Columns
    Task<List<SemanticColumnDto>> GetColumnsByTableIdAsync(int connectionId, int tableId);
    Task<SemanticColumnDto?> GetColumnByIdAsync(int connectionId, int tableId, int columnId);
    Task<bool> UpdateColumnAsync(int connectionId, int tableId, int columnId, UpdateSemanticColumnRequest request);

    // Metadata import
    Task<ImportMetadataResultDto> ImportMetadataAsync(MetadataImportRequest request);

    // Properties
    Task<List<SemanticPropertyDto>> GetPropertiesAsync(string entityType, int entityId);
    Task<SemanticPropertyDto?> GetPropertyByIdAsync(int id);
    Task<SemanticPropertyDto> AddPropertyAsync(CreatePropertyRequest request);
    Task<bool> UpdatePropertyAsync(int id, UpdatePropertyRequest request);
    Task<bool> DeletePropertyAsync(int id);
}
