using Domain.RiskFields;

namespace Infrastructure.Repositories;

internal class RiskFieldConfigRepository : Repository<RiskFieldConfig>, IRiskFieldConfigRepository
{
    public RiskFieldConfigRepository(ApplicationDbContext dbContext)
         : base(dbContext)
    {
    }
}
