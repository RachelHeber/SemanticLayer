using SemanticLayer.DAL.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SemanticLayer.DAL.Interfaces
{
    public interface IConnectionRepository
    {
        Task<List<Connection>> GetAllAsync();
        Task<Connection?> GetByIdAsync(int id);
        Task<Connection> AddAsync(Connection connection);
        Task UpdateAsync(Connection connection);
        Task DeleteAsync(int id);
        // Get semantic table (including columns) for a given connection/schema/table
        Task<SemanticTable?> GetSemanticTableWithColumnsAsync(int connectionId, string schema, string tableName);
        Task<List<SemanticTable>> GetSemanticTablesByConnectionAsync(int connectionId);

        Task<SemanticTable> AddSemanticTableAsync(SemanticTable table);
        Task UpdateSemanticTableAsync(SemanticTable table);
        Task DeleteSemanticTableAsync(SemanticTable table);

        Task<SemanticColumn> AddSemanticColumnAsync(SemanticColumn column);
        Task UpdateSemanticColumnAsync(SemanticColumn column);
        Task DeleteSemanticColumnAsync(SemanticColumn column);
        Task<List<SemanticTable>> GetAllSemanticTablesAsync();
        Task<SemanticTable?> GetSemanticTableByIdAsync(int id);
        Task<List<SemanticTable>> FindSemanticTablesBySchemaTableAsync(string schema, string tableName);

        Task<List<SemanticColumn>> GetSemanticColumnsByTableIdAsync(int tableId);
        Task<SemanticColumn?> GetSemanticColumnByIdAsync(int id);

        // Properties
        Task<List<SemanticProperty>> GetPropertiesByEntityAsync(string entityType, int entityId);
        Task<SemanticProperty?> GetPropertyByIdAsync(int id);
        Task<SemanticProperty> AddPropertyAsync(SemanticProperty property);
        Task UpdatePropertyAsync(SemanticProperty property);
        Task DeletePropertyAsync(SemanticProperty property);
    }
}
