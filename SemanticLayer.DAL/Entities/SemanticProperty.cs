using System;

namespace SemanticLayer.DAL.Entities
{
    public class SemanticProperty
    {
        public int Id { get; set; }
        // SemanticTable / SemanticColumn
        public string EntityType { get; set; } = null!;
        public int EntityId { get; set; }
        public string PropertyName { get; set; } = null!;
        public string? PropertyValue { get; set; }
    }
}