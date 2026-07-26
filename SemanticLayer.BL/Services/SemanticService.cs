using SemanticLayer.BL.Interfaces;
using SemanticLayer.BL.Models;
using SemanticLayer.DAL.Interfaces;
using SemanticLayer.DAL.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SemanticLayer.BL.Services;

public class SemanticService : ISemanticService
{
    private readonly IConnectionRepository _repository;

    public SemanticService(IConnectionRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<SemanticTableDto>> GetAllTablesAsync(int connectionId)
    {
        var tables = await _repository.GetSemanticTablesByConnectionAsync(connectionId);
        return tables.Select(t => new SemanticTableDto
        {
            Id = t.Id,
            ConnectionId = t.ConnectionId,
            Schema = t.Schema,
            TableName = t.TableName,
            BusinessName = t.BusinessName,
            Description = t.Description,
            Category = t.Category,
            Visible = t.Visible,
            CreatedAt = t.CreatedAt,
            ModifiedAt = t.ModifiedAt
        }).ToList();
    }

    public async Task<SemanticTableDto?> GetTableByIdAsync(int connectionId, int id)
    {
        var t = await _repository.GetSemanticTableByIdAsync(id);
        if (t == null) return null;
        if (t.ConnectionId != connectionId) return null;
        return new SemanticTableDto
        {
            Id = t.Id,
            ConnectionId = t.ConnectionId,
            Schema = t.Schema,
            TableName = t.TableName,
            BusinessName = t.BusinessName,
            Description = t.Description,
            Category = t.Category,
            Visible = t.Visible,
            CreatedAt = t.CreatedAt,
            ModifiedAt = t.ModifiedAt
        };
    }

    public async Task<bool> UpdateTableAsync(int connectionId, int id, UpdateSemanticTableRequest request)
    {
        var t = await _repository.GetSemanticTableByIdAsync(id);
        if (t == null || t.ConnectionId != connectionId) return false;

        if (request.BusinessName != null) t.BusinessName = request.BusinessName;
        if (request.Description != null) t.Description = request.Description;
        if (request.Category != null) t.Category = request.Category;
        if (request.Visible.HasValue) t.Visible = request.Visible.Value;

        await _repository.UpdateSemanticTableAsync(t);
        return true;
    }

    public async Task<List<SemanticColumnDto>> GetColumnsByTableIdAsync(int connectionId, int tableId)
    {
        var table = await _repository.GetSemanticTableByIdAsync(tableId);
        if (table == null || table.ConnectionId != connectionId) return new List<SemanticColumnDto>();

        var cols = await _repository.GetSemanticColumnsByTableIdAsync(tableId);
        return cols.Select(c => new SemanticColumnDto
        {
            Id = c.Id,
            ColumnName = c.ColumnName,
            BusinessName = c.BusinessName,
            Description = c.Description,
            DataTypeHint = c.DataTypeHint,
            Ordinal = c.Ordinal,
            Visible = c.Visible
        }).ToList();
    }

    public async Task<SemanticColumnDto?> GetColumnByIdAsync(int connectionId, int tableId, int columnId)
    {
        var c = await _repository.GetSemanticColumnByIdAsync(columnId);
        if (c == null || c.SemanticTableId != tableId) return null;
        var table = await _repository.GetSemanticTableByIdAsync(tableId);
        if (table == null || table.ConnectionId != connectionId) return null;
        return new SemanticColumnDto
        {
            Id = c.Id,
            ColumnName = c.ColumnName,
            BusinessName = c.BusinessName,
            Description = c.Description,
            DataTypeHint = c.DataTypeHint,
            Ordinal = c.Ordinal,
            Visible = c.Visible
        };
    }

    public async Task<bool> UpdateColumnAsync(int connectionId, int tableId, int columnId, UpdateSemanticColumnRequest request)
    {
        var c = await _repository.GetSemanticColumnByIdAsync(columnId);
        if (c == null || c.SemanticTableId != tableId) return false;
        var table = await _repository.GetSemanticTableByIdAsync(tableId);
        if (table == null || table.ConnectionId != connectionId) return false;

        if (request.BusinessName != null) c.BusinessName = request.BusinessName;
        if (request.Description != null) c.Description = request.Description;
        if (request.DataTypeHint != null) c.DataTypeHint = request.DataTypeHint;
        if (request.Visible.HasValue) c.Visible = request.Visible.Value;

        await _repository.UpdateSemanticColumnAsync(c);
        return true;
    }

    public async Task<ImportMetadataResultDto> ImportMetadataAsync(MetadataImportRequest request)
    {
        var result = new ImportMetadataResultDto();
        if (request?.Tables == null) return result;

        foreach (var table in request.Tables)
        {
            var matches = await _repository.FindSemanticTablesBySchemaTableAsync(table.Schema, table.TableName);
            if (matches == null || matches.Count == 0)
            {
                result.MissingTables!.Add($"{table.Schema}.{table.TableName}");
                continue;
            }

            foreach (var sem in matches)
            {
                bool tableChanged = false;
                if (table.BusinessName != null && table.BusinessName != sem.BusinessName)
                {
                    sem.BusinessName = table.BusinessName; tableChanged = true;
                }
                if (table.Description != null && table.Description != sem.Description)
                {
                    sem.Description = table.Description; tableChanged = true;
                }
                if (table.Category != null && table.Category != sem.Category)
                {
                    sem.Category = table.Category; tableChanged = true;
                }
                if (tableChanged) { await _repository.UpdateSemanticTableAsync(sem); result.TablesUpdated++; }

                if (table.Columns != null)
                {
                    foreach (var col in table.Columns)
                    {
                        var existing = sem.Columns.FirstOrDefault(c => c.ColumnName == col.ColumnName);
                        if (existing == null)
                        {
                            result.MissingColumns!.Add($"{table.Schema}.{table.TableName}.{col.ColumnName}");
                            continue;
                        }
                        bool colChanged = false;
                        if (col.BusinessName != null && col.BusinessName != existing.BusinessName)
                        {
                            existing.BusinessName = col.BusinessName; colChanged = true;
                        }
                        if (col.Description != null && col.Description != existing.Description)
                        {
                            existing.Description = col.Description; colChanged = true;
                        }
                        if (colChanged) { await _repository.UpdateSemanticColumnAsync(existing); result.ColumnsUpdated++; }
                    }
                }
            }
        }

        return result;
    }

    // Properties
    public async Task<List<SemanticPropertyDto>> GetPropertiesAsync(string entityType, int entityId)
    {
        var props = await _repository.GetPropertiesByEntityAsync(entityType, entityId);
        return props.Select(p => new SemanticPropertyDto
        {
            Id = p.Id,
            EntityType = p.EntityType,
            EntityId = p.EntityId,
            PropertyName = p.PropertyName,
            PropertyValue = p.PropertyValue
        }).ToList();
    }

    public async Task<SemanticPropertyDto?> GetPropertyByIdAsync(int id)
    {
        var p = await _repository.GetPropertyByIdAsync(id);
        if (p == null) return null;
        return new SemanticPropertyDto
        {
            Id = p.Id,
            EntityType = p.EntityType,
            EntityId = p.EntityId,
            PropertyName = p.PropertyName,
            PropertyValue = p.PropertyValue
        };
    }

    public async Task<SemanticPropertyDto> AddPropertyAsync(CreatePropertyRequest request)
    {
        // Validate entity exists
        if (request.EntityType == "SemanticTable")
        {
            var t = await _repository.GetSemanticTableByIdAsync(request.EntityId);
            if (t == null) throw new System.ArgumentException("SemanticTable not found");
        }
        // Could add SemanticColumn support similarly

        var prop = new SemanticProperty
        {
            EntityType = request.EntityType,
            EntityId = request.EntityId,
            PropertyName = request.PropertyName,
            PropertyValue = request.PropertyValue
        };
        var added = await _repository.AddPropertyAsync(prop);
        return new SemanticPropertyDto
        {
            Id = added.Id,
            EntityType = added.EntityType,
            EntityId = added.EntityId,
            PropertyName = added.PropertyName,
            PropertyValue = added.PropertyValue
        };
    }

    public async Task<bool> UpdatePropertyAsync(int id, UpdatePropertyRequest request)
    {
        var p = await _repository.GetPropertyByIdAsync(id);
        if (p == null) return false;
        if (request.PropertyValue != null) p.PropertyValue = request.PropertyValue;
        await _repository.UpdatePropertyAsync(p);
        return true;
    }

    public async Task<bool> DeletePropertyAsync(int id)
    {
        var p = await _repository.GetPropertyByIdAsync(id);
        if (p == null) return false;
        await _repository.DeletePropertyAsync(p);
        return true;
    }
}
