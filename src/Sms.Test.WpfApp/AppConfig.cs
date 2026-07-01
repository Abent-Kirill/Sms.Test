namespace Sms.Test.WpfApp;

/// <summary>
/// Конфигурация WPF-приложения
/// </summary>
public sealed class AppConfig
{
    /// <summary>
    /// Обязательный набор имён переменных среды (массив строк)
    /// </summary>
    public List<string> EnvironmentVariables { get; set; } = [];

    /// <summary>
    /// Необязательные значения по умолчанию (используются, если переменная не существует)
    /// </summary>
    public Dictionary<string, string> Defaults { get; set; } = [];

    /// <summary>
    /// Необязательные комментарии к переменным (столбец «Комментарий»)
    /// </summary>
    public Dictionary<string, string> Comments { get; set; } = [];
}
