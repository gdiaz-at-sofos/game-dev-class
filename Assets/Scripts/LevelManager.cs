using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    public static event System.Action<float> OnTimeChanged;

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

    void Start()
    {
        timeRemaining = timeLimit;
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
            }

            OnTimeChanged?.Invoke(timeRemaining);
        }
    }

    public int GetTimeLimit()
    {
        return timeLimit;
    }
}
