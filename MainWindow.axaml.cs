using Avalonia.Controls;
using Avalonia.Interactivity;
using PW_Lab8.Services;

namespace PW_Lab8;

public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UsernameBox.AttachedToVisualTree += (_, _) => UsernameBox.Focus();
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.IsVisible = true;
        }

        private void ClearError() => ErrorText.IsVisible = false;

        private string GetUsername() => (UsernameBox.Text ?? string.Empty).Trim();

        private void OnLoginClick(object? sender, RoutedEventArgs e)
        {
            ClearError();
            var username = GetUsername();
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Podaj nazwę użytkownika.");
                return;
            }

            if (!UserStore.TryLogin(username))
            {
                ShowError($"Użytkownik „{username}” nie istnieje. Kliknij „Utwórz konto”, aby go dodać.");
                return;
            }

            // Sukces: przechodzimy do okna wyboru gier
            var gameWin = new GameSelectionWindow();
            gameWin.Show();
            Close();
        }

        private void OnCreateClick(object? sender, RoutedEventArgs e)
        {
            ClearError();
            var username = GetUsername();
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Aby utworzyć konto, wpisz nazwę użytkownika.");
                return;
            }

            if (!UserStore.TryCreate(username))
            {
                ShowError($"Użytkownik „{username}” już istnieje — możesz się zalogować.");
                return;
            }

            // Komunikat “na zielono” bez rozbudowanej logiki — użyjemy tego samego pola
            ErrorText.Foreground = Avalonia.Media.Brushes.ForestGreen;
            ErrorText.Text = $"Utworzono konto „{username}”. Teraz kliknij „Zaloguj”.";
            ErrorText.IsVisible = true;

            // Po pokazaniu sukcesu przywróć kolor do czerwonego dla kolejnych błędów
            ErrorText.AttachedToVisualTree += (_, _) =>
                ErrorText.Foreground = Avalonia.Media.Brushes.Red;
        }

        private void OnExitClick(object? sender, RoutedEventArgs e)
        {
            Close(); // zamknij okno główne => zamknie aplikację
        }
    }