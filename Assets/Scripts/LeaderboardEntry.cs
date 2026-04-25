using UnityEngine;
using TMPro;
using UnityEngine.UI;

// This class represents an entry in the leaderboard.
public class LeaderboardEntry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _rankText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _coinsText;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private Image _entryBackground;

    public void DisplayEntry(int rank, LeaderboardEntryData data)
    {
        _rankText.text = rank.ToString();
        _nameText.text = data.playerName;
        _coinsText.text = data.coins.ToString();
        _levelText.text = data.level.ToString();
    }

    public void Highlight()
    {
        SetEntryStyle(new Color(0.15f, 0.1f, 0.9f, 0.8f), Color.yellow, FontStyles.Bold);
    }

    public void SetEntryStyle(Color bgColor, Color fontColor, FontStyles fonstStyle = FontStyles.Normal)
    {
        _entryBackground.color = bgColor;

        _rankText.color = fontColor;
        _rankText.fontStyle = fonstStyle;
        _nameText.color = fontColor;
        _nameText.fontStyle = fonstStyle;
        _levelText.color = fontColor;
        _levelText.fontStyle = fonstStyle;
        _coinsText.color = fontColor;
        _coinsText.fontStyle = fonstStyle;

    }

}