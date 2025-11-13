using Domain.RiskTypes;

namespace Domain.RiskRecords;

public class RiskRecordDynamic
{
    public Guid RiskId { get; set; }
    public RiskType RiskType { get; set; }
    public string? TableName { get; set; }
    public Dictionary<string, string?> Fields { get; set; } = new(); // Column -> Value

    public string? GetValue(string columnName) => Fields.TryGetValue(columnName, out var v) ? v : null;
}
