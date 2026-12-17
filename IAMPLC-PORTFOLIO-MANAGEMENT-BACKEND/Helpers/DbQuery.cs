using System.Data;
using Dapper;

namespace PortfolioManagement.Helpers
{
    public static class DbQuery
    {
        /// <summary>Returns NVL(MAX(column), 0) from a table (same helper as User Management).</summary>
        public static async Task<long> GetMaxIdAsync(
            IDbConnection connection, string tableName, string columnName, IDbTransaction? transaction = null)
        {
            if (string.IsNullOrWhiteSpace(tableName)) throw new ArgumentException("Table name is required.", nameof(tableName));
            if (string.IsNullOrWhiteSpace(columnName)) throw new ArgumentException("Column name is required.", nameof(columnName));

            var sql = $"SELECT NVL(MAX({columnName}), 0) FROM {tableName}";
            return await connection.ExecuteScalarAsync<long>(sql, transaction: transaction);
        }
    }
}
