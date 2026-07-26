using System.Collections.Generic;

namespace SemanticLayer.DAL.Models;

public class DatabaseTableInfo
{
    public string? TableName { get; set; }
    public string? SchemaName { get; set; }
    public List<DatabaseColumnInfo> Columns { get; set; } = new List<DatabaseColumnInfo>();
}
