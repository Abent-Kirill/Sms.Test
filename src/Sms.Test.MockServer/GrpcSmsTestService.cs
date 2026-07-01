using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace Sms.Test.MockServer;

/// <summary>
/// gRPC-реализация SmsTestService (Приложение №3). Отдаёт то же меню, что и HTTP endpoint.
/// Типы MenuItem/Order/GetMenuResponse и т.д. — сгенерированы из proto (namespace Sms.Test).
/// </summary>
public sealed class GrpcSmsTestService : global::Sms.Test.SmsTestService.SmsTestServiceBase
{
    private readonly ILogger<GrpcSmsTestService> _logger;

    public GrpcSmsTestService(ILogger<GrpcSmsTestService> logger) => _logger = logger;

    public override Task<global::Sms.Test.GetMenuResponse> GetMenu(BoolValue request, ServerCallContext context)
    {
        _logger.LogInformation("gRPC GetMenu(withPrice={WithPrice})", request.Value);

        var response = new global::Sms.Test.GetMenuResponse { Success = true, ErrorMessage = string.Empty };
        foreach (var item in MenuStore.Items)
        {
            var menuItem = new global::Sms.Test.MenuItem
            {
                Id = item.Id,
                Article = item.Article,
                Name = item.Name,
                Price = request.Value ? item.Price : 0,
                IsWeighted = item.IsWeighted,
                FullPath = item.FullPath,
            };
            menuItem.Barcodes.AddRange(item.Barcodes);
            response.MenuItems.Add(menuItem);
        }

        return Task.FromResult(response);
    }

    public override Task<global::Sms.Test.SendOrderResponse> SendOrder(global::Sms.Test.Order request, ServerCallContext context)
    {
        _logger.LogInformation("gRPC SendOrder(orderId={OrderId}, items={Count})",
            request.Id, request.OrderItems.Count);

        // Валидация: непустой заказ, известные коды, количество > 0.
        if (request.OrderItems.Count == 0)
            return Task.FromResult(Fail("Заказ не содержит позиций."));

        var unknown = request.OrderItems.Where(i => !MenuStore.Exists(i.Id)).Select(i => i.Id).ToList();
        if (unknown.Count > 0)
            return Task.FromResult(Fail($"Неизвестные коды блюд: {string.Join(", ", unknown)}."));

        if (request.OrderItems.Any(i => i.Quantity <= 0))
            return Task.FromResult(Fail("Количество всех позиций должно быть больше нуля."));

        return Task.FromResult(new global::Sms.Test.SendOrderResponse { Success = true, ErrorMessage = string.Empty });
    }

    private static global::Sms.Test.SendOrderResponse Fail(string message) =>
        new() { Success = false, ErrorMessage = message };
}
