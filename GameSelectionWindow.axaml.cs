using Avalonia.Controls;
using Avalonia.Interactivity;
using PW_Lab8.Services;

namespace PW_Lab8;

public partial class GameSelectionWindow : Window
{
    public GameSelectionWindow()
    {
        InitializeComponent();
        WelcomeText.Text = $"Witaj, {UserStore.CurrentUser}!";
    }

    private void OnLogoutClick(object? sender, RoutedEventArgs routedEventArgs)
    {
        UserStore.Logout();
        var login = new MainWindow();
        login.Show();
        Close();
    }
    
    private void OnMemoryClick(object? sender, RoutedEventArgs e)
        => new MemoryWindow().ShowDialog(this);

    private void OnWarClick(object? sender, RoutedEventArgs e)
        => new WarGameWindow().ShowDialog(this);

    private void OnHistoryClick(object? sender, RoutedEventArgs e)
        => new HistoryWindow().ShowDialog(this);
}