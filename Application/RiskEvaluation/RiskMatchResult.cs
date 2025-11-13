using Domain.RiskTypes;

namespace Application.RiskEvaluation;

public class RiskMatchResult
{
    public RiskType Type { get; set; }
    public Guid RecordId { get; set; } = Guid.Empty;
    public double Score { get; set; } // %
}
