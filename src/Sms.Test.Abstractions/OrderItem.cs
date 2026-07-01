namespace Sms.Test.Abstractions;

/// <summary>
/// Позиция заказа
/// </summary>
public sealed class OrderItem
{
    public string Id { get; set; } = string.Empty;

    public decimal Quantity { get; set; }
}
