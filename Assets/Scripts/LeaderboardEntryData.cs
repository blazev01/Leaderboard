/* 
 * This struct represents the data for a single entry in the leaderboard.
 * The data must be one-to-one with the data in the database
 * and the fields must be in the same order as the columns in the database.
 */
[System.Serializable]
public struct LeaderboardEntryData
{
    public string playerName;
    public int coins;
    public int level;
}
