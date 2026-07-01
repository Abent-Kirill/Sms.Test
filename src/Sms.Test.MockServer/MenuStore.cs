namespace Sms.Test.MockServer;

/// <summary>Нейтральная запись блюда (одна для HTTP и gRPC ответов мок-сервера).</summary>
public sealed record MenuRecord(
    string Id,
    string Article,
    string Name,
    double Price,
    bool IsWeighted,
    string FullPath,
    string[] Barcodes);

/// <summary>
/// Общий in-memory источник меню. Используется и HTTP endpoint'ом, и gRPC-сервисом,
/// чтобы оба транспорта возвращали идентичные данные. Данные взяты из Приложения №1.
/// </summary>
public static class MenuStore
{
    public static readonly IReadOnlyList<MenuRecord> Items =
    [
        new MenuRecord("5979224", "A1004292", "Каша гречневая", 50, false,
            @"ПРОИЗВОДСТВО\Гарниры", new[] { "57890975627974236429" }),
        new MenuRecord("9084246", "A1004293", "Конфеты Коровка", 300, true,
            @"ДЕСЕРТЫ\Развес", Array.Empty<string>()),
        new MenuRecord("1002345", "A1004294", "Борщ", 120, false,
            @"ПРОИЗВОДСТВО\Супы", new[] { "46012345678901" }),
        new MenuRecord("1002346", "A1004295", "Компот", 45, false,
            @"ПРОИЗВОДСТВО\Напитки", Array.Empty<string>()),
    ];

    public static bool Exists(string id) => Items.Any(i => i.Id == id);
}
