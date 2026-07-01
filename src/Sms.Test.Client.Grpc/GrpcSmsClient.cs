using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using Sms.Test.Abstractions;

// Псевдонимы для сгенерированных из proto типов (namespace Sms.Test),
// чтобы не путать их с доменными типами из Sms.Test.Abstractions.
using ProtoService = global::Sms.Test.SmsTestService;
using ProtoMenuItem = global::Sms.Test.MenuItem;
using ProtoOrder = global::Sms.Test.Order;
using ProtoOrderItem = global::Sms.Test.OrderItem;
// Доменные типы конфликтуют по простому имени с proto-типами (общий родительский
// namespace Sms.Test), поэтому ссылаемся на них через явные псевдонимы.
using DomainOrder = global::Sms.Test.Abstractions.Order;
using DomainMenuItem = global::Sms.Test.Abstractions.MenuItem;

namespace Sms.Test.Client.Grpc;

public sealed class GrpcSmsClient : ISmsClient, IDisposable
{
    private readonly GrpcChannel _channel;
    private readonly ProtoService.SmsTestServiceClient _client;

    public GrpcSmsClient(GrpcSmsClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (string.IsNullOrWhiteSpace(options.Address))
            throw new ArgumentException("Не задан адрес gRPC-сервиса.", nameof(options));

        if (options.Address.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

        _channel = GrpcChannel.ForAddress(options.Address);
        _client = new ProtoService.SmsTestServiceClient(_channel);
    }

    public async Task<MenuResult> GetMenuAsync(bool withPrice, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client
                .GetMenuAsync(new BoolValue { Value = withPrice }, cancellationToken: cancellationToken);

            if (!response.Success)
                return MenuResult.Fail(response.ErrorMessage);

            var items = response.MenuItems.Select(Map).ToList();
            return MenuResult.Ok(items);
        }
        catch (Exception ex)
        {
            return MenuResult.Fail($"Ошибка обращения к gRPC-сервису: {ex.Message}");
        }
    }

    public async Task<SendOrderResult> SendOrderAsync(DomainOrder order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        var protoOrder = new ProtoOrder { Id = order.Id.ToString() };
        foreach (var item in order.Items)
        {
            protoOrder.OrderItems.Add(new ProtoOrderItem
            {
                Id = item.Id,
                Quantity = (double)item.Quantity,
            });
        }

        try
        {
            var response = await _client.SendOrderAsync(protoOrder, cancellationToken: cancellationToken);
            return response.Success
                ? SendOrderResult.Ok()
                : SendOrderResult.Fail(response.ErrorMessage);
        }
        catch (Exception ex)
        {
            return SendOrderResult.Fail($"Ошибка обращения к gRPC-сервису: {ex.Message}");
        }
    }

    private static DomainMenuItem Map(ProtoMenuItem dto) => new()
    {
        Id = dto.Id,
        Article = dto.Article,
        Name = dto.Name,
        Price = (decimal)dto.Price,
        IsWeighted = dto.IsWeighted,
        FullPath = dto.FullPath,
        Barcodes = dto.Barcodes.ToArray(),
    };

    public void Dispose() => _channel.Dispose();
}
