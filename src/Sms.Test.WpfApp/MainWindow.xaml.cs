using System.Windows;

namespace Sms.Test.WpfApp;

/// <summary>
/// Главное окно. Логика вынесена в <see cref="MainViewModel"/> (задаётся как DataContext
/// при создании окна в <see cref="App.OnStartup"/>).
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
