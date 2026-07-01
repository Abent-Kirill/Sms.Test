namespace Sms.Test.Abstractions;

/// <summary>
/// Сущность «Заказ». Содержит идентификатор и список позиций
/// </summary>
public sealed class Order
{
    /// <summary>
    /// Идентификатор заказа. По умолчанию — новый GUID
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Позиции заказа
    /// </summary>
    public List<OrderItem> Items { get; } = [];

    /// <summary>
    /// Добавляет позицию в заказ. Если позиция с таким <paramref name="menuItemId"/>
    /// уже есть — количество суммируется
    /// </summary>
    public void AddItem(string menuItemId, decimal quantity)
    {
        var existing = Items.FirstOrDefault(i => i.Id == menuItemId);
        if (existing is null)
        {
            Items.Add(new OrderItem { Id = menuItemId, Quantity = quantity });
        }
        else
        {
            existing.Quantity += quantity;
        }
    }
}