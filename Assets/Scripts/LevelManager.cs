using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    public static event System.Action<int> OnGoalReached;

    [SerializeField] private int goalFishCount = 3;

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

    private void OnEnable()
    {
        ItemManager.OnFishCountChanged += CheckIfGoalReached;
    }

    private void OnDisable()
    {
        ItemManager.OnFishCountChanged -= CheckIfGoalReached;
    }

    public void CheckIfGoalReached(int fishCount)
    {
        if (fishCount >= goalFishCount)
        {
            OnGoalReached?.Invoke(fishCount);
            Destroy(PlayerManager.Instance.gameObject);
            Debug.Log("Goal has been reached!");
        }
    }

    public int GetFishGoal()
    {
        return goalFishCount;
    }
}
