using System;

namespace SemanticLayer.DAL.Entities
{
    public class SemanticColumn
    {
        public int Id { get; set; }
        public int SemanticTableId { get; set; }
        public string ColumnName { get; set; } = null!;
        public string? BusinessName { get; set; }
        public string? Description { get; set; }
        public string? DataTypeHint { get; set; }
        public int Ordinal { get; set; }
        public bool Visible { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
        // Navigation
        public SemanticTable? SemanticTable { get; set; }
    }
}