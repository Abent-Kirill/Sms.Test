using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using Sms.Test.Abstractions;
using Sms.Test.Client.Grpc;
using Sms.Test.Client.Http;
using Sms.Test.ConsoleApp;
using Sms.Test.ConsoleApp.Data;

try { 
        Console.OutputEncoding = Encoding.UTF8; 
    } catch { }

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddEnvironmentVariables()
    .AddCommandLine(args)
    .Build();

var settings = configuration.Get<AppConfig>() ?? new AppConfig();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console(
        restrictedToMinimumLevel: LogEventLevel.Information,
        outputTemplate: "{Message:lj}{NewLine}")
    .WriteTo.File(
        path: Path.Combine("logs", "test-sms-console-app-.log"),
        rollingInterval: RollingInterval.Day,
        restrictedToMinimumLevel: LogEventLevel.Debug,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    await RunAsync(settings);
}
catch (Exception ex)
{
    Ui.Info($"Непредвиденная ошибка: {ex.Message}");
    Log.Debug(ex, "Подробности непредвиденной ошибки");
}
finally
{
    await Log.CloseAndFlushAsync();
    Console.ReadKey();
}

return;

static async Task RunAsync(AppConfig settings)
{
    Ui.Info("=== Тестовое консольное приложение SmartMealService ===");

    await using var db = CreateDbContext(settings.Database);
    Ui.Info($"Инициализация БД (провайдер: {settings.Database.Provider})...");
    await db.Database.EnsureCreatedAsync();
    Ui.Info("БД и таблица готовы.");

    var client = CreateClient(settings);
    try
    {
        Ui.Info($"Запрос меню с сервера (транспорт: {settings.Client.Type})...");
        var menuResult = await client.GetMenuAsync(withPrice: true);

        if (!menuResult.Success)
        {
            Ui.Info($"Не удалось получить меню: {menuResult.ErrorMessage}");
            return;
        }

        await SaveMenuAsync(db, menuResult.Items);
        Ui.Info($"Получено блюд: {menuResult.Items.Count}. Данные сохранены в БД.");
        Ui.Info("");
        Ui.Info("Список блюд:");
        foreach (var item in menuResult.Items)
        {
            var price = item.Price.ToString(CultureInfo.InvariantCulture);
            Ui.Info($"{item.Name} – {item.Id} ({item.Article}) – {price}");
        }
        Ui.Info("");

        var order = new Order();

        var positions = ReadOrderPositions(menuResult.Items);

        foreach (var (id, quantity) in positions)
            order.AddItem(id, quantity);

        Ui.Info("Отправка заказа на сервер...");
        var sendResult = await client.SendOrderAsync(order);

        Ui.Info(sendResult.Success ? "УСПЕХ" : $"Ошибка отправки заказа: {sendResult.ErrorMessage}");
    }
    finally
    {
        (client as IDisposable)?.Dispose();
    }
}

// Создаёт контекст БД для выбранного провайдера.
static AppDbContext CreateDbContext(DatabaseConfig cfg)
{
    var builder = new DbContextOptionsBuilder<AppDbContext>();
    switch (cfg.Provider.Trim().ToLowerInvariant())
    {
        case "postgres":
        case "postgresql":
            builder.UseNpgsql(cfg.Postgres);
            break;
        case "sqlite":
            builder.UseSqlite(cfg.Sqlite);
            break;
        default:
            throw new InvalidOperationException(
                $"Неизвестный провайдер БД: '{cfg.Provider}'. Допустимо: Postgres или Sqlite.");
    }

    return new AppDbContext(builder.Options);
}

// Выбирает реализацию клиента по конфигурации (Часть 1 — HTTP, Часть 2 — gRPC).
static ISmsClient CreateClient(AppConfig settings) =>
    settings.Client.Type.Trim().ToLowerInvariant() switch
    {
        "http" => new HttpSmsClient(settings.Http),
        "grpc" => new GrpcSmsClient(settings.Grpc),
        _ => throw new InvalidOperationException(
            $"Неизвестный тип клиента: '{settings.Client.Type}'. Допустимо: Http или Grpc."),
    };

// Upsert меню по Id.
static async Task SaveMenuAsync(AppDbContext db, IReadOnlyList<MenuItem> items)
{
    foreach (var item in items)
    {
        var entity = await db.MenuItems.FindAsync(item.Id) ?? new MenuItemEntity { Id = item.Id };
        entity.Article = item.Article;
        entity.Name = item.Name;
        entity.Price = item.Price;
        entity.IsWeighted = item.IsWeighted;
        entity.FullPath = item.FullPath;
        entity.Barcodes = item.Barcodes.ToList();
        entity.FetchedAtUtc = DateTime.UtcNow;

        if (db.Entry(entity).State == EntityState.Detached)
            await db.MenuItems.AddAsync(entity);
    }

    await db.SaveChangesAsync();
}

// Цикл ввода позиций заказа с валидацией: коды должны существовать, количество > 0.
static List<(string Id, decimal Quantity)> ReadOrderPositions(IReadOnlyList<MenuItem> menu)
{
    var knownIds = menu.Select(m => m.Id).ToHashSet(StringComparer.Ordinal);

    while (true)
    {
        Ui.Info("Введите позиции заказа в формате Код1:Количество1;Код2:Количество2;... :");
        var line = Console.ReadLine();
        Ui.Detail($"Пользовательский ввод: {line}");

        if (TryParsePositions(line, knownIds, out var positions, out var error))
            return positions;

        Ui.Info($"Некорректный ввод: {error} Повторите попытку.");
    }
}

// Разбор и валидация строки заказа. Возвращает false с описанием первой ошибки.
static bool TryParsePositions(
    string? line,
    HashSet<string> knownIds,
    out List<(string Id, decimal Quantity)> positions,
    out string error)
{
    positions = [];
    error = string.Empty;

    if (string.IsNullOrWhiteSpace(line))
    {
        error = "строка пуста.";
        return false;
    }

    var segments = line.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    if (segments.Length == 0)
    {
        error = "не введено ни одной позиции.";
        return false;
    }

    foreach (var segment in segments)
    {
        var parts = segment.Split(':', StringSplitOptions.TrimEntries);
        if (parts.Length != 2)
        {
            error = $"позиция '{segment}' должна быть в формате Код:Количество.";
            return false;
        }

        var code = parts[0];
        if (!knownIds.Contains(code))
        {
            error = $"код '{code}' отсутствует в меню.";
            return false;
        }

        var quantityRaw = parts[1].Replace(',', '.');
        if (!decimal.TryParse(quantityRaw, NumberStyles.Any, CultureInfo.InvariantCulture, out var quantity))
        {
            error = $"количество '{parts[1]}' для кода '{code}' не является числом.";
            return false;
        }

        if (quantity <= 0)
        {
            error = $"количество для кода '{code}' должно быть больше нуля.";
            return false;
        }

        positions.Add((code, quantity));
    }

    return true;
}
