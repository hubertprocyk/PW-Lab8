using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using PW_Lab8.Services;

namespace PW_Lab8;

public partial class MemoryWindow : Window {
    private enum Suit {
        Clubs,
        Diamonds,
        Hearts,
        Spades
    }

    private class Card {
        public int Rank; // 1..13 (A..K)
        public Suit Suit; // kolor
        public bool IsFaceUp; // odwrócona?
        public bool IsMatched; // zniknięta para?
    }

    private readonly List<Card> _cards = []; // 52 szt.
    private readonly List<Button> _buttons = []; // 1:1 z kartami
    private readonly Random _rng = new Random();

    private int _firstIndex = -1; // indeks pierwszej odkrytej karty
    private bool _busy; // blokada klików na czas animacji/opóźnień

    private readonly Stopwatch _sw = new Stopwatch();

    private readonly DispatcherTimer _uiTimer = new DispatcherTimer {
        Interval = TimeSpan.FromMilliseconds(100)
    };

    public MemoryWindow() {
        InitializeComponent();
        InitDeck();
        BuildBoard();

        _uiTimer.Tick += (_, _) =>
            TimerText.Text = $"Czas: {_sw.Elapsed.TotalSeconds:0.0} s";

        Opened += (_, _) => {
            _sw.Restart();
            _uiTimer.Start();
        };
        Closing += (_, _) => {
            _uiTimer.Stop();
            _sw.Stop();
        };
    }

    private void InitDeck() {
        _cards.Clear();
        foreach (var s in Enum.GetValues<Suit>())
            for (var r = 1; r <= 13; r++)
                _cards.Add(new Card { Rank = r, Suit = s, IsFaceUp = false, IsMatched = false });

        // Tasowanie
        for (var i = _cards.Count - 1; i > 0; i--) {
            var j = _rng.Next(i + 1);
            (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
        }
    }

    private void BuildBoard() {
        Board.Children.Clear();
        _buttons.Clear();

        for (var i = 0; i < _cards.Count; i++) {
            var btn = new Button {
                Tag = i,
                Content = "❓", // zakryta
                FontSize = 18,
                Margin = new Avalonia.Thickness(2),
                MinWidth = 60,
                MinHeight = 80
            };
            btn.Click += OnCardClick;
            _buttons.Add(btn);
            Board.Children.Add(btn);
            ApplyVisual(i); // ustal wygląd wg stanu karty
        }
    }

    private async void OnCardClick(object? sender, RoutedEventArgs e) {
        if (_busy) return;
        if (sender is not Button btn) return;

        var idx = (int)btn.Tag!;
        var card = _cards[idx];
        if (card.IsMatched || card.IsFaceUp) return;

        // Odkryj bieżącą
        card.IsFaceUp = true;
        ApplyVisual(idx);

        if (_firstIndex == -1) {
            // To pierwsza karta w parze
            _firstIndex = idx;
            return;
        }

        // Druga karta
        _busy = true;

        var a = _firstIndex;
        _firstIndex = -1;

        var ca = _cards[a];
        var cb = _cards[idx];

        var match = ca.Rank == cb.Rank;

        if (match) {
            // Para trafiona -> "znikają", ale miejsce zostaje (Opacity=0)
            await Task.Delay(150); // krótki moment, by gracz zobaczył
            ca.IsMatched = cb.IsMatched = true;
        } else {
            // Nietrafione -> zakryj po chwili
            await Task.Delay(700);
            ca.IsFaceUp = cb.IsFaceUp = false;
        }

        ApplyVisual(a);
        ApplyVisual(idx);

        _busy = false;
        if (_cards.All(c => c.IsMatched))
            FinishGame();
    }

    private void ApplyVisual(int index) {
        var c = _cards[index];
        var btn = _buttons[index];

        if (c.IsMatched) {
            btn.Content = null;
            btn.Background = Brushes.Transparent;
            btn.BorderBrush = Brushes.Transparent;
            btn.Opacity = 0.0; // znika, ale zajmuje miejsce w siatce
            btn.IsHitTestVisible = false; // nieklikalne
            return;
        }

        btn.Opacity = 1.0;
        btn.IsHitTestVisible = true;
        btn.BorderBrush = Brushes.Gray;

        if (c.IsFaceUp) {
            btn.Content = CardLabel(c);
            btn.Background = Brushes.White;
            btn.FontWeight = FontWeight.SemiBold;

            // Kolor czcionki: karo/♥ czerwone, ♣/♠ czarne
            var red = c.Suit is Suit.Diamonds or Suit.Hearts;
            btn.Foreground = red ? Brushes.IndianRed : Brushes.Black;
        } else {
            btn.Content = "❓";
            btn.Background = Brushes.LightGray;
            btn.Foreground = Brushes.Black;
            btn.FontWeight = FontWeight.Normal;
        }
    }

    private static string CardLabel(Card c) {
        var rank = c.Rank switch {
            1 => "A",
            11 => "J",
            12 => "Q",
            13 => "K",
            _ => c.Rank.ToString()
        };
        var suit = c.Suit switch {
            Suit.Clubs => "♣️",
            Suit.Diamonds => "♦️",
            Suit.Hearts => "♥️",
            Suit.Spades => "♠️",
            _ => "❓"
        };
        return $"{rank}{suit}";
    }

    private void FinishGame() {
        _uiTimer.Stop();
        _sw.Stop();

        // Zapis wyniku (zaokrąglamy do najbliższej sekundy)
        var seconds = (int)Math.Round(_sw.Elapsed.TotalSeconds);
        var user = UserStore.CurrentUser ?? "anon";
        UserStore.AddMemoryScore(user, seconds);

        // Zamknij okno po zapisie
        Close();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e) {
        // Bez zapisu — po prostu zamknij
        Close();
    }
}