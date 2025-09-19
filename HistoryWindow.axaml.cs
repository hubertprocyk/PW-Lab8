using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PW_Lab8.Services;

namespace PW_Lab8;

public partial class HistoryWindow : Window {
    public HistoryWindow() {
        InitializeComponent();
        BuildUi();
    }

    private void BuildUi() {
        var user = UserStore.CurrentUser ?? "anon";
        HeaderText.Text = $"Historia - {user}";

        // --- Wojna: suma wygranych/przegranych ---
        var wins = UserStore.WarResults.Count(r => r.User == user && r.Won);
        var losses = UserStore.WarResults.Count(r => r.User == user && !r.Won);
        WarSummaryText.Text = $"Wygrane: {wins}   |   Przegrane: {losses}";

        // --- Memory: lista czasów (rosnąco) ---
        MemoryContainer.Children.Clear();
        var times = UserStore.MemoryScores
            .Where(s => s.User == user)
            .Select(s => s.Seconds)
            .OrderBy(s => s)
            .ToList();

        if (times.Count == 0) {
            MemoryContainer.Children.Add(new TextBlock {
                Text = "Brak wyników.",
                Margin = new Thickness(4, 2)
            });
        } else {
            var i = 1;
            foreach (var t in times) {
                MemoryContainer.Children.Add(new TextBlock {
                    Text = $"{i}. {t} s",
                    Margin = new Thickness(4, 2)
                });
                i++;
            }
        }
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}