using System.Collections.ObjectModel;
using Serilog;

namespace Sms.Test.WpfApp;

/// <summary>
/// ViewModel главного окна: загружает набор переменных среды, инициализирует
/// отсутствующие значениями по умолчанию и сохраняет изменения.
/// </summary>
public sealed class MainViewModel
{
    private readonly AppConfig _config;

    public MainViewModel(AppConfig config)
    {
        _config = config;
        Variables = [];
        Load();
    }

    public ObservableCollection<EnvVariableRow> Variables { get; }

    /// <summary>
    /// Чтение переменных при запуске. Если переменная не существует — создаётся
    /// со значением по умолчанию (и сразу записывается на уровень пользователя).
    /// </summary>
    private void Load()
    {
        foreach (var name in _config.EnvironmentVariables)
        {
            var current = EnvironmentVariableService.Get(name);
            string value;

            if (current is null)
            {
                value = _config.Defaults.TryGetValue(name, out var def) ? def : string.Empty;
                EnvironmentVariableService.Set(name, value);
                Log.Information("Инициализирована переменная среды {Name} = \"{Value}\"", name, value);
            }
            else
            {
                value = current;
            }

            var comment = _config.Comments.TryGetValue(name, out var c) ? c : string.Empty;
            var row = new EnvVariableRow(name, value, comment);
            row.ValueChanged += OnValueChanged;
            Variables.Add(row);
        }
    }

    /// <summary>
    /// Запись изменённого значения переменной + фиксация факта изменения в лог
    /// </summary>
    private void OnValueChanged(EnvVariableRow row, string oldValue, string newValue)
    {
        EnvironmentVariableService.Set(row.Field, newValue);
        Log.Information("Изменена переменная среды {Name}: \"{Old}\" -> \"{New}\"", row.Field, oldValue, newValue);
    }
}
