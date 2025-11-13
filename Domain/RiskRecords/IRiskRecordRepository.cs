using Domain.RiskTypes;

namespace Domain.RiskRecords;

public interface IRiskRecordRepository
{
    Task<IReadOnlyList<RiskRecordDynamic>> GetRecordsByTable(RiskType type);
}
