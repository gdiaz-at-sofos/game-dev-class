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
        fishCount = GetComponentsInChildren<GoodFishController>().Length;
        OnFishCountChanged?.Invoke(fishCount);
    }

    private void OnEnable()
    {
        GoodFishController.OnFishCollected += UpdateFishCount;
    }

    private void OnDisable()
    {
        GoodFishController.OnFishCollected -= UpdateFishCount;
    }

    public void UpdateFishCount()
    {
        fishCount = Mathf.Max(0, fishCount - 1);
        OnFishCountChanged?.Invoke(fishCount);
    }
}
