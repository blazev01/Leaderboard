using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Leaderboard : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LeaderboardGen _leaderboardGen;
    [SerializeField] private GameObject _entryPrefab;
    [SerializeField] private RectTransform _entryParent;
    [SerializeField] private RectTransform _scrollView;

    [Header("Leaderboard Settings")]
    [SerializeField] private int _maxEntries = 100;
    [SerializeField] private Color _altEntryColor = new(0.1f, 0.1f, 0.1f, 0.1f);

    [Header("Animation Settings")]
    [SerializeField] private float _animationDuration = 1.0f;
    [SerializeField] private float _scrollDuration = 1.0f;

    private List<GameObject> _activeEntries = new();
    private RectTransform _selfEntry;

    private void OnDisable()
    {
        CleanUpLeaderboard();
    }

    // Opens the leaderboard and populates it with data sorted by coins, then scrolls to the player's own entry
    public void ShowLeaderboardByCoinRank()
    {
        AnimateOpen();
        PopulateLeaderboard(_maxEntries, false);
        ViewSelfEntry();
    }

    // Opens the leaderboard and populates it with data sorted by level, then scrolls to the player's own entry
    public void ShowLeaderboardByLevelRank()
    {
        AnimateOpen();
        PopulateLeaderboard(_maxEntries, true);
        ViewSelfEntry();
    }

    // Gets the leaderboard data and displays it as multiple leaderboard entries
    public void PopulateLeaderboard(int entryCount, bool rankByLevel)
    {
        if (_leaderboardGen == null)
        {
            Debug.LogError($"[{this}] ERROR: LeaderboardGen is not a component of {name}.");
            return;
        }

        if (_entryPrefab == null || _entryParent == null)
        {
            Debug.LogError($"[{this}] ERROR: Entry prefab or parent is not assigned in the inspector.");
            return;
        }

        List<LeaderboardEntryData> data;
        if (rankByLevel) data = _leaderboardGen.GetLeaderboardDataRankedByLevel(entryCount);
        else data = _leaderboardGen.GetLeaderboardDataRankedByCoins(entryCount);

        if (_activeEntries.Count > 0) CleanUpLeaderboard();
        for (int i = 0; i < data.Count; i++)
        {
            CreateEntry(i + 1, data[i]);
        }
    }

    // Scrolls the leaderboard to the player's own entry
    public void ViewSelfEntry()
    {
        _entryParent.anchoredPosition = Vector2.zero; // Reset scroll position before scrolling to self entry
        StartCoroutine(ScrollToSelfNextFrame());

    }

    private IEnumerator ScrollToSelfNextFrame()
    {
        yield return null; // Wait one frame for VerticalLayoutGroup to settle

        if (_selfEntry != null && _scrollView != null)
        {
            float selfEntryPosY = _selfEntry.anchoredPosition.y + (_selfEntry.rect.height / 2);
            float scrollOffset = Mathf.Clamp(-selfEntryPosY, 0, _entryParent.rect.height - _scrollView.rect.height);
            _entryParent.DOAnchorPosY(scrollOffset, _scrollDuration);
            Debug.Log($"[{this}] Scrolling to self entry at position {scrollOffset}");
        }
        else
        {
             Debug.LogWarning($"[{this}] WARNING: Self entry not found or scroll view not assigned. Cannot scroll to self entry.");
        }
    }

    // Clean up the leaderboard entries
    public void CleanUpLeaderboard()
    {
        foreach (var entry in _activeEntries) Destroy(entry);
        _activeEntries.Clear();
        _selfEntry = null;
    }

    // Creates a single leaderboard entry and adds it to the leaderboard display
    private void CreateEntry(int rank, LeaderboardEntryData entryData)
    {
        GameObject entryObject = Instantiate(_entryPrefab, _entryParent);
        LeaderboardEntry entry = entryObject.GetComponent<LeaderboardEntry>();

        _activeEntries.Add(entryObject);
        entry.DisplayEntry(rank, entryData);

        if (entryData.playerName == GameManager.Instance.PlayerName)
        {
            // Highlight the player's own entry
            entry.Highlight();
            _selfEntry = entryObject.GetComponent<RectTransform>();
        }
        else if (rank % 2 == 0)
        {
            // Alternate background color for even-ranked entries for better readability
            entry.SetEntryStyle(_altEntryColor, Color.white);
        }
    }

    public void AnimateOpen()
    {
        if (gameObject.activeSelf) return; // Prevent re-opening if already open
        gameObject.SetActive(true);
        transform.DOScale(Vector3.one, _animationDuration);
    }

    public void AnimateClose()
    {
        if (!gameObject.activeSelf) return; // Prevent re-closing if already closed
        transform.DOScale(Vector3.zero, _animationDuration);
        StartCoroutine(DeactivateSelf());
    }

    private IEnumerator DeactivateSelf()
    {
        yield return new WaitForSeconds(_animationDuration);
        gameObject.SetActive(false);
    }

}
