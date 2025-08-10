using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance { get; private set; }
    public static event System.Action<int> OnFishCountChanged;

    private int fishCollected = 0;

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
        OnFishCountChanged?.Invoke(fishCollected);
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
        fishCollected++;
        OnFishCountChanged?.Invoke(fishCollected);
    }
}
