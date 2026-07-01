namespace Sms.Test.Client.Http;

// DTO-обёртки для обмена с сервером по HTTP. Имена полей соответствуют примерам
// из Приложений №1 и №2 (PascalCase).

/// <summary>Обёртка запроса: команда + её параметры.</summary>
internal sealed class CommandRequest<TParams>
{
    public string Command { get; set; } = string.Empty;
    public TParams CommandParameters { get; set; } = default!;
}

/// <summary>Параметры запроса №1 (GetMenu).</summary>
internal sealed class GetMenuParameters
{
    public bool WithPrice { get; set; }
}

/// <summary>Параметры запроса №2 (SendOrder).</summary>
internal sealed class SendOrderParameters
{
    public string OrderId { get; set; } = string.Empty;
    public List<SendOrderItemDto> MenuItems { get; set; } = new();
}

/// <summary>
/// Позиция заказа в запросе. ВАЖНО: в примере Приложения №2 Quantity передаётся
/// строкой ("1", "0.408"), поэтому здесь тип string (форматируется инвариантной культурой).
/// </summary>
internal sealed class SendOrderItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Quantity { get; set; } = string.Empty;
}

/// <summary>Общая часть ответа сервера (Success/ErrorMessage есть всегда).</summary>
internal class CommandResponseBase
{
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}

/// <summary>Ответ на запрос №1 (GetMenu) с полезной нагрузкой Data.</summary>
internal sealed class GetMenuResponse : CommandResponseBase
{
    public GetMenuData? Data { get; set; }
}

internal sealed class GetMenuData
{
    public List<MenuItemDto> MenuItems { get; set; } = new();
}

/// <summary>Блюдо в ответе сервера.</summary>
internal sealed class MenuItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Article { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsWeighted { get; set; }
    public string FullPath { get; set; } = string.Empty;
    public List<string> Barcodes { get; set; } = new();
}

/// <summary>Ответ на запрос №2 (SendOrder) — без Data.</summary>
internal sealed class SendOrderResponse : CommandResponseBase
{
}
