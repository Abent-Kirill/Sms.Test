using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Sms.Test.MockServer;

var builder = WebApplication.CreateBuilder(args);

// Два endpoint'а Kestrel:
//   - 5080: HTTP/1.1 для REST (общий endpoint с Basic-аутентификацией);
//   - 5081: HTTP/2 без TLS (h2c) для gRPC.
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5080, o => o.Protocols = HttpProtocols.Http1);
    options.ListenLocalhost(5081, o => o.Protocols = HttpProtocols.Http2);
});

builder.Services.AddGrpc();

var app = builder.Build();

var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

// Учётные данные Basic-аутентификации (настраиваются в appsettings.json).
var authUser = app.Configuration["Auth:Username"] ?? "demo";
var authPass = app.Configuration["Auth:Password"] ?? "demo";

// gRPC-сервис (Часть 2).
app.MapGrpcService<GrpcSmsTestService>();

// Единый HTTP endpoint (Часть 1). Сервер ВСЕГДА отвечает 200; ошибки — через Success=false.
app.MapPost("/api/sms", async (HttpContext context) =>
{
    if (!IsAuthorized(context.Request, authUser, authPass))
        return Results.Json(Error<HttpResponseBase>(string.Empty, "Ошибка аутентификации."));

    string body;
    using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8))
        body = await reader.ReadToEndAsync();

    JsonElement root;
    try
    {
        root = JsonSerializer.Deserialize<JsonElement>(body);
    }
    catch
    {
        return Results.Json(Error<HttpResponseBase>(string.Empty, "Некорректное тело запроса (невалидный JSON)."));
    }

    var command = root.TryGetProperty("Command", out var cmd) ? cmd.GetString() ?? string.Empty : string.Empty;

    return command switch
    {
        "GetMenu" => Results.Json(HandleGetMenu(root)),
        "SendOrder" => Results.Json(HandleSendOrder(root)),
        _ => Results.Json(Error<HttpResponseBase>(command, $"Неизвестная команда: '{command}'.")),
    };
});

app.Run();

// --- Обработчики команд ---

static HttpGetMenuResponse HandleGetMenu(JsonElement root)
{
    var withPrice = root.TryGetProperty("CommandParameters", out var p)
                    && p.TryGetProperty("WithPrice", out var wp)
                    && wp.ValueKind == JsonValueKind.True;

    var response = new HttpGetMenuResponse { Command = "GetMenu", Success = true };
    foreach (var item in MenuStore.Items)
    {
        response.Data.MenuItems.Add(new HttpMenuItemDto
        {
            Id = item.Id,
            Article = item.Article,
            Name = item.Name,
            Price = withPrice ? item.Price : 0,
            IsWeighted = item.IsWeighted,
            FullPath = item.FullPath,
            Barcodes = item.Barcodes.ToList(),
        });
    }

    return response;
}

static HttpSendOrderResponse HandleSendOrder(JsonElement root)
{
    if (!root.TryGetProperty("CommandParameters", out var p))
        return Error<HttpSendOrderResponse>("SendOrder", "Отсутствует CommandParameters.");

    if (!p.TryGetProperty("MenuItems", out var items) || items.ValueKind != JsonValueKind.Array || items.GetArrayLength() == 0)
        return Error<HttpSendOrderResponse>("SendOrder", "Заказ не содержит позиций.");

    foreach (var el in items.EnumerateArray())
    {
        var id = el.TryGetProperty("Id", out var idEl) ? idEl.GetString() ?? string.Empty : string.Empty;
        if (!MenuStore.Exists(id))
            return Error<HttpSendOrderResponse>("SendOrder", $"Неизвестный код блюда: '{id}'.");

        // Quantity передаётся строкой ("1", "0.408"); проверяем, что > 0.
        var quantityRaw = el.TryGetProperty("Quantity", out var qEl)
            ? (qEl.ValueKind == JsonValueKind.String ? qEl.GetString() : qEl.GetRawText())
            : null;

        if (!decimal.TryParse(quantityRaw, NumberStyles.Any, CultureInfo.InvariantCulture, out var quantity) || quantity <= 0)
            return Error<HttpSendOrderResponse>("SendOrder", $"Некорректное количество для кода '{id}'.");
    }

    return new HttpSendOrderResponse { Command = "SendOrder", Success = true };
}

// --- Вспомогательное ---

static bool IsAuthorized(HttpRequest request, string user, string pass)
{
    if (!AuthenticationHeaderValue.TryParse(request.Headers.Authorization, out var header)
        || !string.Equals(header.Scheme, "Basic", StringComparison.OrdinalIgnoreCase)
        || string.IsNullOrEmpty(header.Parameter))
    {
        return false;
    }

    string decoded;
    try
    {
        decoded = Encoding.UTF8.GetString(Convert.FromBase64String(header.Parameter));
    }
    catch
    {
        return false;
    }

    var separator = decoded.IndexOf(':');
    if (separator < 0)
        return false;

    return decoded[..separator] == user && decoded[(separator + 1)..] == pass;
}

// Фабрика негативного ответа нужного типа (формат JSON одинаковый: Command/Success/ErrorMessage).
static T Error<T>(string command, string message) where T : HttpResponseBase, new() =>
    new()
    { Command = command, Success = false, ErrorMessage = message };
