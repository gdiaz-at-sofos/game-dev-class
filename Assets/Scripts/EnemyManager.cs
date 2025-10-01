using UnityEngine;

public class EnemyManager : MonoBehaviour
{
  public static EnemyManager Instance { get; private set; }
  public static event System.Action<int> OnEnemyCountChanged;

  private int enemyCount = 0;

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
    enemyCount = FindObjectsOfType<EnemyController>().Length;
    OnEnemyCountChanged?.Invoke(enemyCount);
  }

  public void IncreaseEnemyCount()
  {
    enemyCount++;
    OnEnemyCountChanged?.Invoke(enemyCount);
  }

  public void DecreaseEnemyCount()
  {
    enemyCount--;
    OnEnemyCountChanged?.Invoke(enemyCount);
  }

  public int GetEnemyCount()
  {
    return enemyCount;
  }
}
