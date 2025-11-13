using Domain.Abstractions;

namespace Domain.RiskFields;

public class RiskFieldConfig : Entity
{
    public string Name { get; set; } = string.Empty;      // Logical field name
    public string Column { get; set; } = string.Empty;    // Column in DB
    public double Weight { get; set; }                    // 0..1
}
