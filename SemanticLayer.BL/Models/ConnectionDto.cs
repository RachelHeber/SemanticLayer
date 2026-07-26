namespace SemanticLayer.BL.Models;

public class ConnectionDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? ConnectionString { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
}
