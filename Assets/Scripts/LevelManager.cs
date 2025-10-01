using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    public static event System.Action<float> OnTimeChanged;
    public static event System.Action<int> OnRemainingEnemiesChanged;

    [SerializeField] private int timeLimit = 30;

    private float timeRemaining = 0;
    private bool timeLimitReached = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        EnemyManager.OnEnemyCountChanged += CheckKillGoal;
    }

    void OnDisable()
    {
        EnemyManager.OnEnemyCountChanged -= CheckKillGoal;
    }

    void Start()
    {
        timeRemaining = timeLimit;
        OnTimeChanged?.Invoke(timeRemaining);
    }

    void Update()
    {
        if (timeLimitReached) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                timeLimitReached = true;
                GameManager.Instance.LoseLevel();
            }

            OnTimeChanged?.Invoke(timeRemaining);
        }
    }

    public int GetTimeLimit()
    {
        return timeLimit;
    }

    private void CheckKillGoal(int currentEnemyCount)
    {
        if (currentEnemyCount <= 0)
        {
            GameManager.Instance.WinLevel();
        }
        OnRemainingEnemiesChanged?.Invoke(currentEnemyCount);
    }
}
