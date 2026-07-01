namespace Sms.Test.MockServer;

public class HttpResponseBase
{
    public string Command { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}

public sealed class HttpGetMenuResponse : HttpResponseBase
{
    public HttpGetMenuData Data { get; set; } = new();
}

public sealed class HttpGetMenuData
{
    public List<HttpMenuItemDto> MenuItems { get; set; } = [];
}

public sealed class HttpMenuItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Article { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
    public bool IsWeighted { get; set; }
    public string FullPath { get; set; } = string.Empty;
    public List<string> Barcodes { get; set; } = [];
}

public sealed class HttpSendOrderResponse : HttpResponseBase
{
}
