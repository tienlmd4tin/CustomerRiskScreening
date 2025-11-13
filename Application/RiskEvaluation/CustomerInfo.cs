namespace Application.RiskEvaluation;

public class CustomerInfo
{
    public string IdNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string BirthYear { get; set; } = string.Empty;
    public string Hometown { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;

    public string? GetValue(string fieldName)
    {
        return fieldName switch
        {
            nameof(IdNumber) => IdNumber,
            nameof(FullName) => FullName,
            nameof(BirthYear) => BirthYear,
            nameof(Hometown) => Hometown,
            nameof(Company) => Company,
            nameof(JobTitle) => JobTitle,
            _ => null
        };
    }
}
