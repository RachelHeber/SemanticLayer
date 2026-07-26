using SemanticLayer.BL.Interfaces;
using SemanticLayer.BL.Models;
using SemanticLayer.DAL.Interfaces;
using SemanticLayer.DAL.Entities;
using SemanticLayer.DAL.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SemanticLayer.BL.Services;

public class ConnectionService : IConnectionService
{
    private readonly IConnectionRepository _repository;
    private readonly ISchemaService _schemaService;

    public ConnectionService(IConnectionRepository repository, ISchemaService schemaService)
    {
        _repository = repository;
        _schemaService = schemaService;
    }

    public async Task<List<ConnectionDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return entities.ConvertAll(ToDto);
    }

    public async Task<ConnectionDto?> GetByIdAsync(int id)
    {
        var e = await _repository.GetByIdAsync(id);
        return e == null ? null : ToDto(e);
    }

    public async Task<ConnectionDto> CreateAsync(CreateConnectionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new System.ArgumentException("Name is required", nameof(request.Name));
        if (string.IsNullOrWhiteSpace(request.ConnectionString))
            throw new System.ArgumentException("ConnectionString is required", nameof(request.ConnectionString));

        var entity = new Connection
        {
            Name = request.Name!,
            ConnectionString = request.ConnectionString!,
            CreatedAt = System.DateTime.UtcNow,
            ModifiedAt = System.DateTime.UtcNow
        };

        var created = await _repository.AddAsync(entity);
        return ToDto(created);
    }

    private static ConnectionDto ToDto(Connection e)
    {
        return new ConnectionDto
        {
            Id = e.Id,
            Name = e.Name,
            ConnectionString = e.ConnectionString,
            CreatedAt = e.CreatedAt,
            ModifiedAt = e.ModifiedAt
        };
    }

    public async Task<List<DatabaseTableInfo>> GetSchemaAsync(int connectionId)
    {
        var entity = await _repository.GetByIdAsync(connectionId);
        if (entity == null)
            return new List<DatabaseTableInfo>();

        var connectionInfo = new DatabaseConnectionInfo
        {
            ConnectionId = entity.Id.ToString(),
            Name = entity.Name,
            ConnectionString = entity.ConnectionString,
            Provider = null
        };

        var schema = await _schemaService.GetSchemaAsync(connectionInfo);
        return schema;
    }

    public async Task<List<ColumnPreviewDto>?> GetUnifiedColumnsAsync(int connectionId, string schemaName, string tableName)
    {
        var entity = await _repository.GetByIdAsync(connectionId);
        if (entity == null)
            return null;

        var connectionInfo = new DatabaseConnectionInfo
        {
            ConnectionId = entity.Id.ToString(),
            Name = entity.Name,
            ConnectionString = entity.ConnectionString
        };

        var sourceTables = await _schemaService.GetSchemaAsync(connectionInfo);
        var src = sourceTables.FirstOrDefault(t => string.Equals(t.SchemaName, schemaName, System.StringComparison.OrdinalIgnoreCase) && string.Equals(t.TableName, tableName, System.StringComparison.OrdinalIgnoreCase));
        if (src == null) return null; // source table not found

        var semTable = await _repository.GetSemanticTableWithColumnsAsync(connectionId, schemaName, tableName);

        var result = new List<ColumnPreviewDto>();

        if (semTable != null)
        {
            var semColsByName = semTable.Columns.ToDictionary(c => c.ColumnName, c => c, System.StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < src.Columns.Count; i++)
            {
                var s = src.Columns[i];
                semColsByName.TryGetValue(s.ColumnName ?? string.Empty, out var semCol);
                var colDto = new ColumnPreviewDto
                {
                    ColumnName = s.ColumnName ?? string.Empty,
                    DataType = s.DataType,
                    IsNullable = s.IsNullable,
                    IsPrimaryKey = s.IsPrimaryKey,
                    SemanticColumnId = semCol?.Id,
                    BusinessName = semCol?.BusinessName ?? (s.ColumnName ?? string.Empty),
                    Description = semCol?.Description,
                    DataTypeHint = semCol?.DataTypeHint ?? s.DataType,
                    Ordinal = semCol?.Ordinal ?? i,
                    Visible = semCol?.Visible ?? true,
                    HasSemantic = semCol != null,
                    IsProperty = false,
                    PropertyId = null
                };
                result.Add(colDto);
            }
        }
        else
        {
            for (int i = 0; i < src.Columns.Count; i++)
            {
                var s = src.Columns[i];
                var colDto = new ColumnPreviewDto
                {
                    ColumnName = s.ColumnName ?? string.Empty,
                    DataType = s.DataType,
                    IsNullable = s.IsNullable,
                    IsPrimaryKey = s.IsPrimaryKey,
                    SemanticColumnId = null,
                    BusinessName = s.ColumnName ?? string.Empty,
                    Description = null,
                    DataTypeHint = s.DataType,
                    Ordinal = i,
                    Visible = true,
                    HasSemantic = false,
                    IsProperty = false,
                    PropertyId = null
                };
                result.Add(colDto);
            }
        }

        // Append virtual properties (associated with the semantic table)
        int? semanticTableId = semTable?.Id;
        var semCols = semTable?.Columns;
        if (semanticTableId == null)
        {
            var matches = await _repository.FindSemanticTablesBySchemaTableAsync(schemaName, tableName);
            if (matches != null && matches.Count > 0)
            {
                semanticTableId = matches[0].Id;
                semCols = await _repository.GetSemanticColumnsByTableIdAsync(semanticTableId.Value);
            }
        }

        if (semanticTableId != null)
        {
            var props = await _repository.GetPropertiesByEntityAsync("SemanticTable", semanticTableId.Value);
            if (props != null && props.Count > 0)
            {
                // Avoid duplicates: track existing column names
                var existingNames = new System.Collections.Generic.HashSet<string>(result.Select(r => r.ColumnName), System.StringComparer.OrdinalIgnoreCase);
                int propIndex = 0;
                foreach (var p in props)
                {
                    if (string.IsNullOrWhiteSpace(p.PropertyName)) continue;
                    if (existingNames.Contains(p.PropertyName)) continue; // do not duplicate physical columns

                    var semCol = semCols?.FirstOrDefault(c => string.Equals(c.ColumnName, p.PropertyName, System.StringComparison.OrdinalIgnoreCase));
                    var propDto = new ColumnPreviewDto
                    {
                        ColumnName = p.PropertyName,
                        DataType = null,
                        IsNullable = null,
                        IsPrimaryKey = null,
                        SemanticColumnId = semCol?.Id,
                        BusinessName = semCol?.BusinessName ?? p.PropertyName,
                        Description = semCol?.Description,
                        DataTypeHint = semCol?.DataTypeHint,
                        Ordinal = semCol?.Ordinal ?? (src.Columns.Count + propIndex),
                        Visible = semCol?.Visible ?? true,
                        HasSemantic = semCol != null,
                        IsProperty = true,
                        PropertyId = p.Id
                    };
                    result.Add(propDto);
                    existingNames.Add(p.PropertyName);
                    propIndex++;
                }
            }
        }

        return result;
    }

    public async Task<ImportResultDto?> ImportSchemaAsync(int connectionId)
    {
        var connection = await _repository.GetByIdAsync(connectionId);
        if (connection == null) return null;

        var connectionInfo = new DatabaseConnectionInfo
        {
            ConnectionId = connection.Id.ToString(),
            Name = connection.Name,
            ConnectionString = connection.ConnectionString
        };

        var sourceTables = await _schemaService.GetSchemaAsync(connectionInfo);

        var existing = await _repository.GetSemanticTablesByConnectionAsync(connectionId);
        var existingMap = existing.ToDictionary(t => (t.Schema, t.TableName), t => t);

        var now = System.DateTime.UtcNow;

        int tablesAdded = 0, tablesUpdated = 0, tablesRemoved = 0;
        int colsAdded = 0, colsUpdated = 0, colsRemoved = 0;

        // Track which existing tables are seen
        var seenExistingTables = new System.Collections.Generic.HashSet<int>();

        // Process source tables
        foreach (var src in sourceTables)
        {
            var key = (Schema: src.SchemaName ?? string.Empty, TableName: src.TableName ?? string.Empty);
            if (existingMap.TryGetValue(key, out var semTable))
            {
                // Update basic metadata (preserve semantic fields)
                semTable.ModifiedAt = now;
                // ensure schema/table name remain in sync
                semTable.Schema = src.SchemaName ?? semTable.Schema;
                semTable.TableName = src.TableName ?? semTable.TableName;
                await _repository.UpdateSemanticTableAsync(semTable);
                tablesUpdated++;
                seenExistingTables.Add(semTable.Id);

                // Sync columns
                var existingCols = semTable.Columns.ToDictionary(c => c.ColumnName, c => c);
                var seenExistingCols = new System.Collections.Generic.HashSet<int>();
                for (int i = 0; i < src.Columns.Count; i++)
                {
                    var sc = src.Columns[i];
                    var colName = sc.ColumnName ?? string.Empty;
                    if (existingCols.TryGetValue(colName, out var semCol))
                    {
                        bool changed = false;
                        // Preserve BusinessName/Description/Visible
                        if (semCol.DataTypeHint != sc.DataType)
                        {
                            semCol.DataTypeHint = sc.DataType;
                            changed = true;
                        }
                        if (semCol.Ordinal != i)
                        {
                            semCol.Ordinal = i;
                            changed = true;
                        }
                        if (changed)
                        {
                            semCol.ModifiedAt = now;
                            await _repository.UpdateSemanticColumnAsync(semCol);
                            colsUpdated++;
                        }
                        seenExistingCols.Add(semCol.Id);
                    }
                    else
                    {
                        // Add new column
                        var newCol = new SemanticLayer.DAL.Entities.SemanticColumn
                        {
                            SemanticTableId = semTable.Id,
                            ColumnName = colName,
                            DataTypeHint = sc.DataType,
                            Ordinal = i,
                            Visible = true,
                            CreatedAt = now,
                            ModifiedAt = now
                        };
                        await _repository.AddSemanticColumnAsync(newCol);
                        colsAdded++;
                    }
                }

                // Remove columns not in source
                foreach (var ec in semTable.Columns)
                {
                    if (!seenExistingCols.Contains(ec.Id))
                    {
                        await _repository.DeleteSemanticColumnAsync(ec);
                        colsRemoved++;
                    }
                }
            }
            else
            {
                // Add new semantic table
                var newTable = new SemanticLayer.DAL.Entities.SemanticTable
                {
                    ConnectionId = connectionId,
                    Schema = src.SchemaName ?? string.Empty,
                    TableName = src.TableName ?? string.Empty,
                    BusinessName = null,
                    Description = null,
                    Category = null,
                    Visible = true,
                    CreatedAt = now,
                    ModifiedAt = now
                };
                var addedTable = await _repository.AddSemanticTableAsync(newTable);
                tablesAdded++;

                // Add columns
                for (int i = 0; i < src.Columns.Count; i++)
                {
                    var sc = src.Columns[i];
                    var newCol = new SemanticLayer.DAL.Entities.SemanticColumn
                    {
                        SemanticTableId = addedTable.Id,
                        ColumnName = sc.ColumnName ?? string.Empty,
                        DataTypeHint = sc.DataType,
                        Ordinal = i,
                        Visible = true,
                        CreatedAt = now,
                        ModifiedAt = now
                    };
                    await _repository.AddSemanticColumnAsync(newCol);
                    colsAdded++;
                }
            }
        }

        // Remove semantic tables that are not in source
        var sourceKeys = new System.Collections.Generic.HashSet<(string Schema, string Table)>(sourceTables.Select(s => (s.SchemaName ?? string.Empty, s.TableName ?? string.Empty)));
        foreach (var et in existing)
        {
            var key = (et.Schema, et.TableName);
            if (!sourceKeys.Contains(key))
            {
                // count columns to be removed
                var colCount = et.Columns?.Count ?? 0;
                await _repository.DeleteSemanticTableAsync(et);
                tablesRemoved++;
                colsRemoved += colCount;
            }
        }

        var result = new ImportResultDto
        {
            ConnectionId = connectionId,
            TablesAdded = tablesAdded,
            TablesUpdated = tablesUpdated,
            TablesRemoved = tablesRemoved,
            ColumnsAdded = colsAdded,
            ColumnsUpdated = colsUpdated,
            ColumnsRemoved = colsRemoved
        };

        return result;
    }

    public async Task<List<TableWithSemanticDto>> GetAllSourceTablesWithSemanticAsync(int connectionId)
    {
        var connection = await _repository.GetByIdAsync(connectionId);
        if (connection == null) return new List<TableWithSemanticDto>();

        var connectionInfo = new DatabaseConnectionInfo
        {
            ConnectionId = connection.Id.ToString(),
            Name = connection.Name,
            ConnectionString = connection.ConnectionString
        };

        var sourceTables = await _schemaService.GetSchemaAsync(connectionInfo);

        var result = new List<TableWithSemanticDto>();

        foreach (var src in sourceTables)
        {
            var schema = src.SchemaName ?? string.Empty;
            var table = src.TableName ?? string.Empty;
            var sem = await _repository.GetSemanticTableWithColumnsAsync(connectionId, schema, table);

            var dto = new TableWithSemanticDto
            {
                SchemaName = schema,
                TableName = table,
                HasSemanticMetadata = sem != null,
                BusinessName = sem?.BusinessName ?? table,
                Description = sem?.Description,
                Category = sem?.Category,
                Visible = sem?.Visible ?? true
            };

            result.Add(dto);
        }

        return result;
    }

}
