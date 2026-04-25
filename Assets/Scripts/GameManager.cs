using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private string _playerName = "Vaughn";
    [SerializeField] private int _coins = 5000;
    [SerializeField] private int _level = 23;

    public string PlayerName => _playerName;
    public int Coins => _coins;
    public int Level => _level;


    public static GameManager Instance {  get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
