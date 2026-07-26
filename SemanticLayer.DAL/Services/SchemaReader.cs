using Microsoft.Data.SqlClient;
using SemanticLayer.DAL.Interfaces;
using SemanticLayer.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SemanticLayer.DAL.Services;

public class SchemaReader : ISchemaReader
{
    public async Task<List<DatabaseTableInfo>> GetDatabaseSchemaAsync(DatabaseConnectionInfo connectionInfo)
    {
        var result = new List<DatabaseTableInfo>();
        if (connectionInfo?.ConnectionString == null)
            return result;

        await using var connection = new SqlConnection(connectionInfo.ConnectionString);
        await connection.OpenAsync();

        // Get tables
        var getTablesCmd = new SqlCommand(@"SELECT TABLE_SCHEMA, TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_SCHEMA, TABLE_NAME", connection);
        await using (var reader = await getTablesCmd.ExecuteReaderAsync())
        {
            var tables = new List<(string Schema, string Name)>();
            while (await reader.ReadAsync())
            {
                var schema = reader.GetString(0);
                var name = reader.GetString(1);
                tables.Add((schema, name));
            }
            reader.Close();

            foreach (var (schema, name) in tables)
            {
                var tableInfo = new DatabaseTableInfo { SchemaName = schema, TableName = name };

                // Get columns for the table
                var columnsCmd = new SqlCommand(@"SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = @schema AND TABLE_NAME = @table ORDER BY ORDINAL_POSITION", connection);
                columnsCmd.Parameters.AddWithValue("@schema", schema);
                columnsCmd.Parameters.AddWithValue("@table", name);

                var pkColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                // Get primary key columns
                var pkCmd = new SqlCommand(@"
SELECT kcu.COLUMN_NAME
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu
  ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME AND tc.TABLE_SCHEMA = kcu.TABLE_SCHEMA AND tc.TABLE_NAME = kcu.TABLE_NAME
WHERE tc.TABLE_SCHEMA = @schema AND tc.TABLE_NAME = @table AND tc.CONSTRAINT_TYPE = 'PRIMARY KEY'", connection);
                pkCmd.Parameters.AddWithValue("@schema", schema);
                pkCmd.Parameters.AddWithValue("@table", name);

                await using (var pkReader = await pkCmd.ExecuteReaderAsync())
                {
                    while (await pkReader.ReadAsync())
                    {
                        pkColumns.Add(pkReader.GetString(0));
                    }
                }

                await using (var colReader = await columnsCmd.ExecuteReaderAsync())
                {
                    while (await colReader.ReadAsync())
                    {
                        var colName = colReader.GetString(0);
                        var dataType = colReader.IsDBNull(1) ? null : colReader.GetString(1);
                        var isNullable = false;
                        var isNullableStr = colReader.IsDBNull(2) ? "NO" : colReader.GetString(2);
                        isNullable = string.Equals(isNullableStr, "YES", StringComparison.OrdinalIgnoreCase);

                        var columnInfo = new DatabaseColumnInfo
                        {
                            ColumnName = colName,
                            DataType = dataType,
                            IsNullable = isNullable,
                            IsPrimaryKey = pkColumns.Contains(colName)
                        };
                        tableInfo.Columns.Add(columnInfo);
                    }
                }

                result.Add(tableInfo);
            }
        }

        return result;
    }
}
