using SemanticLayer.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SemanticLayer.BL.Interfaces;

public interface ISchemaService
{
    Task<List<DatabaseTableInfo>> GetSchemaAsync(DatabaseConnectionInfo connectionInfo);
}
