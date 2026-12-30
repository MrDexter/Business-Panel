namespace BusinessPanel.Models;

public record PaginatedRecord<T>(
    int TotalRows,
    IEnumerable<T> Data
);

public record UserLogs
{
    public int Id {get; init;}
    public string EventType { get; init; } = "";
    public string PlayerId { get; init; } = "";
    public string PerformedBy { get; init; } = "";
    public string TargetName { get; init; } = "";
    public string PerformedByName { get; init; } = "";
    public string Details { get; init; } = "";
    public DateTime CreatedAt { get; init; }
}

public class ApiException : Exception
{
    public string Code { get; }

    public ApiException(string message, string code) : base(message)
    {
        Code = code;
    }
}