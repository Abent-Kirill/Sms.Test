using Sms.Test.Client.Grpc;
using Sms.Test.Client.Http;

namespace Sms.Test.ConsoleApp;

public sealed class AppConfig
{
    public DatabaseConfig Database { get; set; } = new();
    public ClientConfig Client { get; set; } = new();
    public HttpSmsClientOptions Http { get; set; } = new();
    public GrpcSmsClientOptions Grpc { get; set; } = new();
}

public sealed class DatabaseConfig
{
    public string Provider { get; set; } = "Postgres";

    /// <summary>
    /// Строка подключения к PostgreSQL
    /// </summary>
    public string Postgres { get; set; } = string.Empty;

    /// <summary>
    /// Строка подключения к SQLite (запасной вариант)
    /// </summary>
    public string Sqlite { get; set; } = "Data Source=sms-test.db";
}

public sealed class ClientConfig
{
    public string Type { get; set; } = "Http";
}
