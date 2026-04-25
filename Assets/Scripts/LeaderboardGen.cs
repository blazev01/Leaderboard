using UnityEngine;
using Lexic;
using System.Collections.Generic;
using System.Linq;

// Randomly generates a set of leaderboard data
public class LeaderboardGen : MonoBehaviour
{
    [SerializeField] private int _sampleCount = 5;
    [SerializeField] private bool _printSamples = false;
    [Header("Coin Values")]
    [SerializeField] private int _minCoins = 0;
    [SerializeField] private int _maxCoins = 1000000;
    [Header("Level Values")]
    [SerializeField] private int _minLevel = 1;
    [SerializeField] private int _maxLevel = 500;

    private NameGenerator _nameGenerator;

    private void Awake()
    {
        _nameGenerator = GetComponent<NameGenerator>();
    }

    void Update()
    {
        // Prints a sample of the generated leaderboard data to the console for testing purposes
        if (_printSamples)
        {
            _printSamples = false;
            var sampleData = GetLeaderboardData(_sampleCount);
            foreach (var item in sampleData)
            {
                Debug.Log($"Player: {item.playerName}, Level: {item.level}, Coins: {item.coins}");
            }
        }
    }

    // Returns a list of randomly generated and unsorted leaderboard entries based on the specified parameters
    public List<LeaderboardEntryData> GetLeaderboardData(int entryCount)
    {
        if (entryCount < 1)
        {
            Debug.LogError("Entry count must be at least 1.");
            return new List<LeaderboardEntryData>();
        }

        // Initializes the list with the player data
        List<LeaderboardEntryData> leaderboardEntries = new();
        leaderboardEntries.Add(
            new() {
                playerName = GameManager.Instance.PlayerName,
                level = GameManager.Instance.Level,
                coins = GameManager.Instance.Coins
            }
        );

        for (int i = 0; i < entryCount - 1; i++)
        {
            LeaderboardEntryData entry = new()
            {
                playerName = _nameGenerator.GetNextRandomName(),
                level = Random.Range(_minLevel, _maxLevel + 1),
                coins = Random.Range(_minCoins, _maxCoins + 1)
            };
            leaderboardEntries.Add(entry);
        }
        return leaderboardEntries;
    }

    // Simulates a call to a backend service that returns the leaderboard data sorted by coins
    public List<LeaderboardEntryData> GetLeaderboardDataRankedByCoins(int entryCount)
    {
        return GetLeaderboardData(entryCount).OrderByDescending(entry => entry.coins).ToList();
    }

    // Simulates a call to a backend service that returns the leaderboard data sorted by level
    public List<LeaderboardEntryData> GetLeaderboardDataRankedByLevel(int entryCount)
    {
        return GetLeaderboardData(entryCount).OrderByDescending(entry => entry.level).ToList();
    }

}
