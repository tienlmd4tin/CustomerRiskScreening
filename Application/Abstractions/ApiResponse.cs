namespace Application.Abstractions;

public class ApiResponse<T>(int code, string status, T data, string message)
{
    public int Code { get; set; } = code;
    public string Status { get; set; } = status;
    public T Data { get; set; } = data;
    public string Message { get; set; } = message;
}
