namespace Domain.RiskRules;

public interface IRiskRuleConfigRepository
{
    Task<RiskRuleConfig[]?> GetAll(CancellationToken cancellationToken = default);
}
