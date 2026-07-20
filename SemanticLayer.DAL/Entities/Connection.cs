using System;
using System.Collections.Generic;

namespace SemanticLayer.DAL.Entities
{
    public class Connection
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? ConnectionStringReference { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
        public ICollection<SemanticTable> SemanticTables { get; set; } = new List<SemanticTable>();
    }
}