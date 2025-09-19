using System.Collections.Generic;

namespace PW_Lab8.Services;

public static class UserStore
{
    private static readonly HashSet<string> Users = [];
    public static string? CurrentUser { get; private set; }
    
    // ======= WYNIKI GIER =======
    // Memory: (użytkownik, czas w sekundach)
    public static readonly List<(string User, int Seconds)> MemoryScores = [];

    // Wojna: (użytkownik, czy wygrał)
    public static readonly List<(string User, bool Won)> WarResults = [];
    private static bool Exists(string username) => Users.Contains(username);

    public static bool TryCreate(string username) => Users.Add(username);

    public static bool TryLogin(string username)
    {
        if (!Exists(username)) return false;
        CurrentUser = username;
        return true;
    }

    public static void Logout() => CurrentUser = null;
    
    public static void AddMemoryScore(string username, int seconds)
        => MemoryScores.Add((username, seconds));
    
    public static void AddWarResult(string user, bool won)
        => WarResults.Add((user, won));
}