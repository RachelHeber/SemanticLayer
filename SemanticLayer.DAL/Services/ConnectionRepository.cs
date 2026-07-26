using Microsoft.EntityFrameworkCore;
using SemanticLayer.DAL.Data;
using SemanticLayer.DAL.Entities;
using SemanticLayer.DAL.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SemanticLayer.DAL.Services
{
    public class ConnectionRepository : IConnectionRepository
    {
        private readonly SemanticDbContext _db;

        public ConnectionRepository(SemanticDbContext db)
        {
            _db = db;
        }

        public async Task<List<Connection>> GetAllAsync()
        {
            return await _db.Connections.AsNoTracking().ToListAsync();
        }

        public async Task<Connection?> GetByIdAsync(int id)
        {
            return await _db.Connections.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Connection> AddAsync(Connection connection)
        {
            connection.CreatedAt = DateTime.UtcNow;
            connection.ModifiedAt = DateTime.UtcNow;
            _db.Connections.Add(connection);
            await _db.SaveChangesAsync();
            return connection;
        }

        public async Task UpdateAsync(Connection connection)
        {
            connection.ModifiedAt = DateTime.UtcNow;
            _db.Connections.Update(connection);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Connections.FindAsync(id);
            if (entity == null) return;
            _db.Connections.Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<SemanticTable?> GetSemanticTableWithColumnsAsync(int connectionId, string schema, string tableName)
        {
            return await _db.SemanticTables
                .AsNoTracking()
                .Include(t => t.Columns)
                .FirstOrDefaultAsync(t => t.ConnectionId == connectionId && t.Schema == schema && t.TableName == tableName);
        }

        public async Task<List<SemanticTable>> GetSemanticTablesByConnectionAsync(int connectionId)
        {
            return await _db.SemanticTables
                .Include(t => t.Columns)
                .Where(t => t.ConnectionId == connectionId)
                .ToListAsync();
        }

        public async Task<List<SemanticTable>> GetAllSemanticTablesAsync()
        {
            return await _db.SemanticTables.Include(t => t.Columns).ToListAsync();
        }

        public async Task<SemanticTable?> GetSemanticTableByIdAsync(int id)
        {
            return await _db.SemanticTables.Include(t => t.Columns).FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<SemanticTable>> FindSemanticTablesBySchemaTableAsync(string schema, string tableName)
        {
            return await _db.SemanticTables.Include(t => t.Columns).Where(t => t.Schema == schema && t.TableName == tableName).ToListAsync();
        }

        public async Task<SemanticTable> AddSemanticTableAsync(SemanticTable table)
        {
            table.CreatedAt = DateTime.UtcNow;
            table.ModifiedAt = DateTime.UtcNow;
            _db.SemanticTables.Add(table);
            await _db.SaveChangesAsync();
            return table;
        }

        public async Task UpdateSemanticTableAsync(SemanticTable table)
        {
            table.ModifiedAt = DateTime.UtcNow;
            _db.SemanticTables.Update(table);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteSemanticTableAsync(SemanticTable table)
        {
            // Remove columns first (cascade should handle it, but ensure load)
            var tracked = await _db.SemanticTables.Include(t => t.Columns).FirstOrDefaultAsync(t => t.Id == table.Id);
            if (tracked != null)
            {
                _db.SemanticTables.Remove(tracked);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<SemanticColumn> AddSemanticColumnAsync(SemanticColumn column)
        {
            column.CreatedAt = DateTime.UtcNow;
            column.ModifiedAt = DateTime.UtcNow;
            _db.SemanticColumns.Add(column);
            await _db.SaveChangesAsync();
            return column;
        }

        public async Task UpdateSemanticColumnAsync(SemanticColumn column)
        {
            column.ModifiedAt = DateTime.UtcNow;
            _db.SemanticColumns.Update(column);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteSemanticColumnAsync(SemanticColumn column)
        {
            var tracked = await _db.SemanticColumns.FindAsync(column.Id);
            if (tracked != null)
            {
                _db.SemanticColumns.Remove(tracked);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<SemanticColumn>> GetSemanticColumnsByTableIdAsync(int tableId)
        {
            return await _db.SemanticColumns.Where(c => c.SemanticTableId == tableId).ToListAsync();
        }

        public async Task<SemanticColumn?> GetSemanticColumnByIdAsync(int id)
        {
            return await _db.SemanticColumns.FirstOrDefaultAsync(c => c.Id == id);
        }

        // Properties
        public async Task<List<SemanticProperty>> GetPropertiesByEntityAsync(string entityType, int entityId)
        {
            return await _db.SemanticProperties.Where(p => p.EntityType == entityType && p.EntityId == entityId).ToListAsync();
        }

        public async Task<SemanticProperty?> GetPropertyByIdAsync(int id)
        {
            return await _db.SemanticProperties.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<SemanticProperty> AddPropertyAsync(SemanticProperty property)
        {
            _db.SemanticProperties.Add(property);
            await _db.SaveChangesAsync();
            return property;
        }

        public async Task UpdatePropertyAsync(SemanticProperty property)
        {
            _db.SemanticProperties.Update(property);
            await _db.SaveChangesAsync();
        }

        public async Task DeletePropertyAsync(SemanticProperty property)
        {
            var tracked = await _db.SemanticProperties.FindAsync(property.Id);
            if (tracked != null)
            {
                _db.SemanticProperties.Remove(tracked);
                await _db.SaveChangesAsync();
            }
        }
    }
}
