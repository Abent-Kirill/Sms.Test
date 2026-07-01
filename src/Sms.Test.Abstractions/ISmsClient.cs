namespace Sms.Test.Abstractions;

/// <summary>
/// Общий контракт клиента сервера SMS
/// </summary>
public interface ISmsClient
{
    /// <summary>
    /// Запрос №1 — получить список Блюд (меню)
    /// </summary>
    /// <param name="withPrice">Передавать ли цены (CommandParameters.WithPrice).</param>
    Task<MenuResult> GetMenuAsync(bool withPrice, CancellationToken cancellationToken = default);

    /// <summary>
    /// Запрос №2 — отправить Заказ на сервер
    /// </summary>
    Task<SendOrderResult> SendOrderAsync(Order order, CancellationToken cancellationToken = default);
}
