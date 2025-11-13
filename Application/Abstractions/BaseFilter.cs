namespace Application.Abstractions;

public class BaseFilter
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public bool IsExport { get; set; } = false;
}
