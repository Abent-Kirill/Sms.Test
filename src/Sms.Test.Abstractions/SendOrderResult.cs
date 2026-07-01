namespace Sms.Test.Abstractions;

/// <summary>
/// Результат отправки заказа
/// </summary>
public sealed class SendOrderResult
{
    public bool Success { get; init; }

    public string ErrorMessage { get; init; } = string.Empty;

    public static SendOrderResult Ok() => new() { Success = true };

    public static SendOrderResult Fail(string errorMessage) =>
        new() { Success = false, ErrorMessage = errorMessage };
}
