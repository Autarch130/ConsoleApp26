using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ЗАДАЧА 1: Система \"Чистый Исток\" ===\n");

        var source1 = new List<int> { 1, 2, 3, 4, 5, 6 };
        var source2 = new List<int> { 3, 4, 5, 6, 7, 8 };
        var source3 = new List<int> { 4, 5, 6, 9, 10 };
        var sources = new List<List<int>> { source1, source2, source3 };
        var blacklist = new List<int> { 5, 10, 15 };

        var result = CleanData(sources, blacklist);
        Console.WriteLine($"Результат: [{string.Join(", ", result)}]");

        Console.WriteLine("\n=== ЗАДАЧА 2: Аналитик релизов ===\n");

        var versionA = new List<string> { "Login", "Logout", "Search", "Profile", "Settings" };
        var versionB = new List<string> { "Login", "Search", "Profile", "DarkMode", "Notifications" };

        var (added, removed) = CompareVersions(versionA, versionB);
        Console.WriteLine($"Добавленные функции: [{string.Join(", ", added)}]");
        Console.WriteLine($"Удалённые функции: [{string.Join(", ", removed)}]");

        Console.WriteLine("\n=== ЗАДАЧА 3: Поиск уникальных интересов ===\n");

        var user1 = new List<string> { "music", "sports", "movies", "travel", "food" };
        var user2 = new List<string> { "sports", "travel", "gaming", "photography", "food" };

        var controversial = FindControversialInterests(user1, user2);
        Console.WriteLine($"Спорные интересы: [{string.Join(", ", controversial)}]");
    }
    static HashSet<int> CleanData(List<List<int>> sources, List<int> blacklist)
    {
        if (sources == null || sources.Count == 0)
            return new HashSet<int>();

        var intersection = new HashSet<int>(sources[0]);

        for (int i = 1; i < sources.Count; i++)
        {
            var currentSet = new HashSet<int>(sources[i]);
            intersection.IntersectWith(currentSet);
        }

        var blacklistSet = new HashSet<int>(blacklist);
        intersection.ExceptWith(blacklistSet);

        return intersection;
    }

    static (HashSet<string> added, HashSet<string> removed) CompareVersions(List<string> versionA, List<string> versionB)
    {
        var setA = new HashSet<string>(versionA);
        var setB = new HashSet<string>(versionB);

        var added = new HashSet<string>(setB);
        added.ExceptWith(setA);

        var removed = new HashSet<string>(setA);
        removed.ExceptWith(setB);

        return (added, removed);
    }

    static HashSet<string> FindControversialInterests(List<string> user1, List<string> user2)
    {
        var set1 = new HashSet<string>(user1);
        var set2 = new HashSet<string>(user2);

        set1.SymmetricExceptWith(set2);

        return set1;
    }
}