namespace SemanticLayer.BL.Models;

public class ImportResultDto
{
    public int ConnectionId { get; set; }
    public int TablesAdded { get; set; }
    public int TablesUpdated { get; set; }
    public int TablesRemoved { get; set; }
    public int ColumnsAdded { get; set; }
    public int ColumnsUpdated { get; set; }
    public int ColumnsRemoved { get; set; }
}
