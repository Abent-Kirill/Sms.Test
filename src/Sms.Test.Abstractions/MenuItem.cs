namespace Sms.Test.Abstractions;

/// <summary>
/// Сущность «Блюдо» (позиция меню)
/// </summary>
public sealed class MenuItem
{
    /// <summary>
    /// Идентификатор блюда (в формате вывода — «Код»). Используется при отправке Заказа
    /// </summary>
    public string Id { get; set; } = string.Empty;
    
    /// <summary>
    /// Артикул блюда
    /// </summary>
    public string Article { get; set; } = string.Empty;

    /// <summary>
    /// Название блюда
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Цена за единицу
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Признак весового товара (количество может быть дробным)
    /// </summary>
    public bool IsWeighted { get; set; }

    /// <summary>
    /// Путь в номенклатуре (категория)
    /// </summary>
    public string FullPath { get; set; } = string.Empty;

    /// <summary>
    /// Список штрихкодов
    /// </summary>
    public IReadOnlyList<string> Barcodes { get; set; } = [];
}
