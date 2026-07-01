namespace Sms.Test.Abstractions;

/// <summary>
/// Результат запроса меню
/// </summary>
public sealed class MenuResult
{
    public bool Success { get; init; }
    public string ErrorMessage { get; init; } = string.Empty;
    public IReadOnlyList<MenuItem> Items { get; init; } = [];

    public static MenuResult Ok(IReadOnlyList<MenuItem> items) =>
        new() { Success = true, Items = items };

    public static MenuResult Fail(string errorMessage) =>
        new() { Success = false, ErrorMessage = errorMessage };
}