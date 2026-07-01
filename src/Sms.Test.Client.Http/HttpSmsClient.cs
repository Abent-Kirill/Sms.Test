using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Sms.Test.Abstractions;

namespace Sms.Test.Client.Http;

public sealed class HttpSmsClient : ISmsClient, IDisposable
{
    private const string GetMenuCommand = "GetMenu";
    private const string SendOrderCommand = "SendOrder";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly HttpClient _httpClient;
    private readonly string _endpoint;
    private readonly bool _ownsHttpClient;

    public HttpSmsClient(HttpSmsClientOptions options)
        : this(new HttpClient(), options, ownsHttpClient: true)
    {
    }

    public HttpSmsClient(HttpClient httpClient, HttpSmsClientOptions options, bool ownsHttpClient = false)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);
        if (string.IsNullOrWhiteSpace(options.BaseUrl))
            throw new ArgumentException("Не задан BaseUrl сервера.", nameof(options));

        _httpClient = httpClient;
        _endpoint = options.BaseUrl;
        _ownsHttpClient = ownsHttpClient;

        var raw = $"{options.Username}:{options.Password}";
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes(raw));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
    }

    public async Task<MenuResult> GetMenuAsync(bool withPrice, CancellationToken cancellationToken = default)
    {
        var request = new CommandRequest<GetMenuParameters>
        {
            Command = GetMenuCommand,
            CommandParameters = new GetMenuParameters { WithPrice = withPrice },
        };

        try
        {
            var response = await SendAsync<GetMenuResponse>(request, cancellationToken).ConfigureAwait(false);
            if (response is null)
                return MenuResult.Fail("Пустой ответ сервера.");
            if (!response.Success)
                return MenuResult.Fail(response.ErrorMessage);

            var items = (response.Data?.MenuItems ?? new List<MenuItemDto>())
                .Select(Map)
                .ToList();
            return MenuResult.Ok(items);
        }
        catch (Exception ex)
        {
            return MenuResult.Fail($"Ошибка обращения к серверу: {ex.Message}");
        }
    }

    public async Task<SendOrderResult> SendOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        var request = new CommandRequest<SendOrderParameters>
        {
            Command = SendOrderCommand,
            CommandParameters = new SendOrderParameters
            {
                OrderId = order.Id.ToString(),
                MenuItems = order.Items
                    .Select(i => new SendOrderItemDto
                    {
                        Id = i.Id,
                        Quantity = i.Quantity.ToString(CultureInfo.InvariantCulture),
                    })
                    .ToList(),
            },
        };

        try
        {
            var response = await SendAsync<SendOrderResponse>(request, cancellationToken).ConfigureAwait(false);
            if (response is null)
                return SendOrderResult.Fail("Пустой ответ сервера.");
            return response.Success
                ? SendOrderResult.Ok()
                : SendOrderResult.Fail(response.ErrorMessage);
        }
        catch (Exception ex)
        {
            return SendOrderResult.Fail($"Ошибка обращения к серверу: {ex.Message}");
        }
    }

    private async Task<TResponse?> SendAsync<TResponse>(object request, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(request, JsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var httpResponse = await _httpClient.PostAsync(_endpoint, content, cancellationToken).ConfigureAwait(false);

        var body = await httpResponse.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        return JsonSerializer.Deserialize<TResponse>(body, JsonOptions);
    }

    private static MenuItem Map(MenuItemDto dto) => new()
    {
        Id = dto.Id,
        Article = dto.Article,
        Name = dto.Name,
        Price = dto.Price,
        IsWeighted = dto.IsWeighted,
        FullPath = dto.FullPath,
        Barcodes = dto.Barcodes.ToArray(),
    };

    public void Dispose()
    {
        if (_ownsHttpClient)
            _httpClient.Dispose();
    }
}
