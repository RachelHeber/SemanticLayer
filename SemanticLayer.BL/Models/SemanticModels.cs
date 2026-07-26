using System.Collections.Generic;

namespace SemanticLayer.BL.Models;

public class UpdateSemanticTableRequest
{
    public string? BusinessName { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool? Visible { get; set; }
}

public class SemanticTableDto
{
    public int Id { get; set; }
    public int ConnectionId { get; set; }
    public string Schema { get; set; } = null!;
    public string TableName { get; set; } = null!;
    public string? BusinessName { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool Visible { get; set; }
    public System.DateTime CreatedAt { get; set; }
    public System.DateTime ModifiedAt { get; set; }
}

public class SemanticColumnDto
{
    public int Id { get; set; }
    public string ColumnName { get; set; } = null!;
    public string? BusinessName { get; set; }
    public string? Description { get; set; }
    public string? DataTypeHint { get; set; }
    public int Ordinal { get; set; }
    public bool Visible { get; set; }
}

public class ColumnPreviewDto
{
    // Source
    public string ColumnName { get; set; } = null!;
    public string? DataType { get; set; }
    public bool? IsNullable { get; set; }
    public bool? IsPrimaryKey { get; set; }

    // Indicates this row represents a virtual/property rather than a physical source column
    public bool IsProperty { get; set; }

    // If this row represents a property, this is the property id
    public int? PropertyId { get; set; }

    // Semantic enrichment (optional)
    public int? SemanticColumnId { get; set; }
    public string BusinessName { get; set; } = null!;
    public string? Description { get; set; }
    public string? DataTypeHint { get; set; }
    public int Ordinal { get; set; }
    public bool Visible { get; set; }
    public bool HasSemantic { get; set; }
}

public class UpdateSemanticColumnRequest
{
    public string? BusinessName { get; set; }
    public string? Description { get; set; }
    public string? DataTypeHint { get; set; }
    public bool? Visible { get; set; }
}

public class MetadataImportRequest
{
    public List<ImportTableMetadata>? Tables { get; set; }
}

public class ImportTableMetadata
{
    public string Schema { get; set; } = null!;
    public string TableName { get; set; } = null!;
    public string? BusinessName { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public List<ImportColumnMetadata>? Columns { get; set; }
}

public class ImportColumnMetadata
{
    public string ColumnName { get; set; } = null!;
    public string? BusinessName { get; set; }
    public string? Description { get; set; }
}

public class ImportMetadataResultDto
{
    public List<string>? MissingTables { get; set; } = new List<string>();
    public List<string>? MissingColumns { get; set; } = new List<string>();
    public int TablesUpdated { get; set; }
    public int ColumnsUpdated { get; set; }
}

public class SemanticPropertyDto
{
    public int Id { get; set; }
    public string EntityType { get; set; } = null!;
    public int EntityId { get; set; }
    public string PropertyName { get; set; } = null!;
    public string? PropertyValue { get; set; }
}

public class CreatePropertyRequest
{
    public string EntityType { get; set; } = null!;
    public int EntityId { get; set; }
    public string PropertyName { get; set; } = null!;
    public string? PropertyValue { get; set; }
}

public class UpdatePropertyRequest
{
    public string? PropertyValue { get; set; }
}

public class TableWithSemanticDto
{
    public string SchemaName { get; set; } = null!;
    public string TableName { get; set; } = null!;
    // Semantic enrichment
    public string BusinessName { get; set; } = null!;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool Visible { get; set; }
    public bool HasSemanticMetadata { get; set; }
}
