using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PW_Lab8.Services;

namespace PW_Lab8;

public partial class WarGameWindow : Window {
    private enum Suit {
        Clubs,
        Diamonds,
        Hearts,
        Spades
    }

    private class Card {
        public int Rank; // 2..14 (J=11, Q=12, K=13, A=14)
        public Suit Suit;
    }

    private Queue<Card> _p1 = new(); // stos gracza
    private Queue<Card> _p2 = new(); // stos komputera
    private readonly Random _rng = new();

    private Card? _lastP1;
    private Card? _lastP2;

    private bool _gameOver;

    public WarGameWindow() {
        InitializeComponent();
        InitGame();
        RefreshUi();
    }

    // Inicjalizacja 
    private void InitGame() {
        var deck = new List<Card>(52);
        foreach (var s in Enum.GetValues<Suit>())
            for (var r = 2; r <= 14; r++)
                deck.Add(new Card { Rank = r, Suit = s });

        // tasowanie 
        for (var i = deck.Count - 1; i > 0; i--) {
            var j = _rng.Next(i + 1);
            (deck[i], deck[j]) = (deck[j], deck[i]);
        }

        _p1.Clear();
        _p2.Clear();
        for (var i = 0; i < deck.Count; i++) {
            if (i % 2 == 0) _p1.Enqueue(deck[i]);
            else _p2.Enqueue(deck[i]);
        }

        _lastP1 = _lastP2 = null;
        _gameOver = false;
    }

    // Główna tura
    private void OnNextClick(object? sender, RoutedEventArgs e) {
        if (_gameOver) return;
        StepRound();
    }

    private void StepRound() {
        // Jeśli ktoś nie ma kart — koniec
        if (_p1.Count == 0 || _p2.Count == 0) {
            EndGame();
            return;
        }

        var log = new StringBuilder();

        // Każdy wykłada 1 kartę
        var pile = new List<Card>();
        _lastP1 = _p1.Dequeue();
        pile.Add(_lastP1);
        _lastP2 = _p2.Dequeue();
        pile.Add(_lastP2);

        var cmp = _lastP1.Rank.CompareTo(_lastP2.Rank);
        switch (cmp) {
            case > 0:
                GivePileTo(_p1, pile);
                break;
            case < 0:
                GivePileTo(_p2, pile);
                break;
            default:
                ResolveWar(pile, log);
                break;
        }

        RefreshUi();

        if (_p1.Count == 52 || _p2.Count == 52 || _p1.Count == 0 || _p2.Count == 0)
            EndGame();
    }
    
    private void ResolveWar(List<Card> pile, StringBuilder log) {
        while (true) {
            // Każdy gracz odkłada do 3 kart zakrytych, o ile stać go jeszcze na kartę odkrytą
            var dropDown = 0;
            for (var i = 0; i < 3; i++) {
                if (_p1.Count > 1) {
                    pile.Add(_p1.Dequeue());
                    dropDown++;
                } else break;
            }

            dropDown = 0;
            for (var i = 0; i < 3; i++) {
                if (_p2.Count > 1) {
                    pile.Add(_p2.Dequeue());
                    dropDown++;
                } else break;
            }

            // Karta odkryta — jeśli ktoś nie może, przegrywa grę
            Card? w1 = null, w2 = null;

            if (_p1.Count == 0) {
                // wszystkie karty idą do G2, by „posiadał całą talię”
                GivePileTo(_p2, pile);
                _p2 = new Queue<Card>(_p2.Concat(_p1)); // na wszelki wypadek
                _p1.Clear();
                return;
            }

            if (_p2.Count == 0) {
                GivePileTo(_p1, pile);
                _p1 = new Queue<Card>(_p1.Concat(_p2));
                _p2.Clear();
                return;
            }

            w1 = _p1.Dequeue();
            pile.Add(w1);
            w2 = _p2.Dequeue();
            pile.Add(w2);

            _lastP1 = w1;
            _lastP2 = w2;

            var cmp = w1.Rank.CompareTo(w2.Rank);
            switch (cmp) {
                case > 0:
                    GivePileTo(_p1, pile);
                    return;
                case < 0:
                    GivePileTo(_p2, pile);
                    return;
            }
        }
    }

    private static void GivePileTo(Queue<Card> winner, List<Card> pile) {
        // Zwycięzca zabiera karty w kolejności, w jakiej lądowały na stole
        foreach (var c in pile)
            winner.Enqueue(c);
        pile.Clear();
    }

    private static string CardLabel(Card c) {
        var rank = c.Rank switch {
            <= 10 => c.Rank.ToString(),
            11 => "J",
            12 => "Q",
            13 => "K",
            14 => "A",
            _ => "?"
        };
        var suit = c.Suit switch {
            Suit.Clubs => "♣️",
            Suit.Diamonds => "♦️",
            Suit.Hearts => "♥️",
            Suit.Spades => "♠️",
            _ => "?"
        };
        return $"{rank}{suit}";
    }

    // UI / zakończenie
    private void RefreshUi() {
        P1Count.Text = $"Gracz - karty: {_p1.Count}";
        P2Count.Text = $"Komputer - karty: {_p2.Count}";
        P1Last.Text = _lastP1 == null ? "" : CardLabel(_lastP1);
        P2Last.Text = _lastP2 == null ? "" : CardLabel(_lastP2);
    }

    private void EndGame() {
        if (_gameOver) return;
        _gameOver = true;

        var playerWon = _p1.Count == 52 || _p2.Count == 0;
        var user = UserStore.CurrentUser ?? "anon";
        UserStore.AddWarResult(user, playerWon);

        LogText.Text += Environment.NewLine +
                        (playerWon ? "KONIEC: Wygrałeś! 🎉" : "KONIEC: Przegrałeś.");

        // po zapisie wyników blokujemy przycisk tury i pozwalamy zamknąć okno
        NextBtn.IsEnabled = false;
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e) {
        // Zamknij bez zapisu: jeśli gra już się skończyła, wpis był dodany — to prosta wersja
        Close();
    }
}