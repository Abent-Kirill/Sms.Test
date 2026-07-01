namespace Sms.Test.ConsoleApp.Data;

/// <summary>
/// Запись таблицы меню. Хранит полученные от сервера Блюда.
/// Barcodes сериализуются в JSON-строку
/// </summary>
public sealed class MenuItemEntity
{
    public string Id { get; set; } = string.Empty;
    public string Article { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsWeighted { get; set; }
    public string FullPath { get; set; } = string.Empty;
    public List<string> Barcodes { get; set; } = new();
    public DateTime FetchedAtUtc { get; set; }
}
