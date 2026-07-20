using System;
using System.Collections.Generic;

namespace SemanticLayer.DAL.Entities
{
    public class SemanticTable
    {
        public int Id { get; set; }
        public int ConnectionId { get; set; }
        public string Schema { get; set; } = null!;
        public string TableName { get; set; } = null!;
        public string? BusinessName { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public bool Visible { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
        public ICollection<SemanticColumn> Columns { get; set; } = new List<SemanticColumn>();
        public ICollection<SemanticProperty> Properties { get; set; } = new List<SemanticProperty>();
        // Navigation
        public Connection? Connection { get; set; }
    }
}