using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Sms.Test.WpfApp;

/// <summary>
/// Строка таблицы: одна переменная среды (Поле / Значение / Комментарий)
/// </summary>
public sealed class EnvVariableRow(string field, string value, string comment) : INotifyPropertyChanged
{
    private string _value = value;

    /// <summary>
    /// Имя переменной
    /// </summary>
    public string Field { get; } = field;

    /// <summary>
    /// Значение переменной (столбец «Значение»)
    /// </summary>
    public string Value
    {
        get => _value;
        set
        {
            var newValue = value ?? string.Empty;
            if (_value == newValue)
                return;

            var oldValue = _value;
            _value = newValue;
            OnPropertyChanged();
            ValueChanged?.Invoke(this, oldValue, newValue);
        }
    }

    /// <summary>
    /// Комментарий (столбец «Комментарий»)
    /// </summary>
    public string Comment { get; set; } = comment;

    /// <summary>
    /// (row, oldValue, newValue)
    /// </summary>
    public event Action<EnvVariableRow, string, string>? ValueChanged;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
