namespace SemanticLayer.DAL.Models;

public class DatabaseColumnInfo
{
    public string? ColumnName { get; set; }
    public string? DataType { get; set; }
    public bool IsNullable { get; set; }
    public bool IsPrimaryKey { get; set; }
}
