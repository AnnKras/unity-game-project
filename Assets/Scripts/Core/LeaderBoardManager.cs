using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public float timeSeconds;
}

[Serializable]
public class LeaderboardData
{
    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
}

public class LeaderboardManager : MonoBehaviour
{
    private const string SaveKey = "Leaderboard_Top5";
    private const int MaxEntries = 5;

    public LeaderboardData LoadTop()
    {
        string json = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrEmpty(json))
            return new LeaderboardData();

        LeaderboardData data = JsonUtility.FromJson<LeaderboardData>(json);
        return data ?? new LeaderboardData();
    }

    public void AddResult(string playerName, float timeSeconds)
    {
        LeaderboardData data = LoadTop();
        data.entries.Add(new LeaderboardEntry
        {
            playerName = string.IsNullOrWhiteSpace(playerName) ? "Игрок" : playerName.Trim(),
            timeSeconds = timeSeconds
        });

        data.entries = data.entries
            .OrderBy(e => e.timeSeconds)
            .Take(MaxEntries)
            .ToList();

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }
}