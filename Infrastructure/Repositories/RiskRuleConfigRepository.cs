using Domain.RiskRules;

namespace Infrastructure.Repositories;

internal class RiskRuleConfigRepository : Repository<RiskRuleConfig>, IRiskRuleConfigRepository
{
    public RiskRuleConfigRepository(ApplicationDbContext dbContext)
         : base(dbContext)
    {
    }
}
