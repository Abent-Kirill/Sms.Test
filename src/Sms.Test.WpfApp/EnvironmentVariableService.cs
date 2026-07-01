namespace Sms.Test.WpfApp;

public sealed class EnvironmentVariableService
{
    private const EnvironmentVariableTarget Target = EnvironmentVariableTarget.User;

    /// <summary>
    /// Возвращает значение переменной либо null, если она не существует
    /// </summary>
    public static string? Get(string name) => Environment.GetEnvironmentVariable(name, Target);

    /// <summary>
    /// Записывает (создаёт/обновляет) значение переменной
    /// </summary>
    public static void Set(string name, string value) => Environment.SetEnvironmentVariable(name, value, Target);
}
