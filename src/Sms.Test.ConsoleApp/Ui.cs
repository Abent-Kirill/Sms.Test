using Serilog;

namespace Sms.Test.ConsoleApp;

/// <summary>
/// Единая точка вывода. Всё, что показывается пользователю, проходит через Serilog,
/// поэтому одновременно попадает и в консоль, и в файл логов
/// (test-sms-console-app-yyyyMMdd.log). Текст передаётся как свойство {Line},
/// чтобы фигурные скобки в данных не воспринимались как шаблон Serilog.
/// </summary>
public static class Ui
{
    /// <summary>
    /// Вывод в консоль и в лог-файл
    /// </summary>
    public static void Info(string text) => Log.Information("{Line}", text);

    /// <summary>
    /// Только в лог-файл (например, фиксация пользовательского ввода)
    /// </summary>
    public static void Detail(string text) => Log.Debug("{Line}", text);
}
