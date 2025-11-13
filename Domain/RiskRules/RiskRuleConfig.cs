using Domain.Abstractions;
using Domain.RiskFields;
using Domain.RiskTypes;

namespace Domain.RiskRules;

public class RiskRuleConfig : Entity
{
    public RiskType Type { get; set; }
    public double Threshold { get; set; }                       // % to hit
    public ICollection<RiskFieldConfig>? Fields { get; set; }   // Navigation property
}
