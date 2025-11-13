using Application.Abstractions.Data;
using Application.Settings;
using Dapper;
using Domain.RiskRecords;
using Domain.RiskTypes;
using Microsoft.Extensions.Options;

namespace Infrastructure.Repositories;

internal class RiskRecordRepository(
    ISqlConnectionFactory sqlConnectionFactory,
    IOptions<RiskMapSetting> setting) : IRiskRecordRepository
{
    public async Task<IReadOnlyList<RiskRecordDynamic>> GetRecordsByTable(RiskType type)
    {
        var tableName = setting?.Value?.RiskRecordMapList?
            .FirstOrDefault(m => m.RiskType == type.ToString())
            ?.TableName;
        var columns = setting?.Value?.RiskRecordMapList?
            .FirstOrDefault(m => m.RiskType == type.ToString())
            ?.Columns;

        if (string.IsNullOrWhiteSpace(tableName))
            throw new InvalidOperationException($"No table mapping found for RiskType '{type}'.");

        if (string.IsNullOrWhiteSpace(tableName))
            throw new InvalidOperationException($"No columns mapping found for RiskType '{type}'.");

        var sql = $"SELECT {columns} FROM [{tableName}] WHERE is_deleted = 0";
        var results = new List<RiskRecordDynamic>();

        using var connection = sqlConnectionFactory.CreateConnection();
        using var reader = await connection.ExecuteReaderAsync(sql);

        while (reader.Read())
        {
            var record = new RiskRecordDynamic
            {
                RiskId = reader["SysId"] is Guid id ? id : Guid.Empty,
                RiskType = type,
                TableName = tableName
            };

            for (int i = 0; i < reader.FieldCount; i++)
            {
                var column = reader.GetName(i);
                var value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                record.Fields[column] = value?.ToString();
            }

            results.Add(record);
        }

        return results;
    }
}
