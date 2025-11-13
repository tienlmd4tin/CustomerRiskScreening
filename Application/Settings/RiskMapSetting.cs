namespace Application.Settings;

public class RiskMapSetting
{
    public const string SectionName = "RiskRecordMapList";
    public List<RiskRecordMap> RiskRecordMapList { get; set; } = new();
}
