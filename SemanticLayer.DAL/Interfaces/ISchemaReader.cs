using SemanticLayer.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SemanticLayer.DAL.Interfaces;

public interface ISchemaReader
{
    Task<List<DatabaseTableInfo>> GetDatabaseSchemaAsync(DatabaseConnectionInfo connectionInfo);
}
