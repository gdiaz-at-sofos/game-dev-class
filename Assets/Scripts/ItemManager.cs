using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance { get; private set; }
    public static event System.Action<int> OnFishCountChanged;

    private int fishCount;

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

    private void Start()
    {
        fishCount = GetComponentsInChildren<Fish>().Length;
        OnFishCountChanged?.Invoke(fishCount);
    }

    private void OnEnable()
    {
        Fish.OnFishCollected += UpdateFishCount;
    }

    private void OnDisable()
    {
        Fish.OnFishCollected -= UpdateFishCount;
    }

    public void UpdateFishCount()
    {
        fishCount = Mathf.Max(0, fishCount - 1);
        OnFishCountChanged?.Invoke(fishCount);
    }
}
