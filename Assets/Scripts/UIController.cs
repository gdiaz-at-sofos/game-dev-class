using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private Image[] HPIcons;
    [SerializeField] private Sprite HPFull;
    [SerializeField] private Sprite HPEmpty;
    [SerializeField] private TextMeshProUGUI fishCollectedText;
    [SerializeField] private TextMeshProUGUI fishGoalText;

    private void Start()
    {
        fishGoalText.text = LevelManager.Instance.GetFishGoal().ToString();
    }

    private void OnEnable()
    {
        PlayerHPController.OnHPChanged += UpdateHPUI;
        ItemManager.OnFishCountChanged += UpdateFishUI;
    }

    private void OnDisable()
    {
        PlayerHPController.OnHPChanged -= UpdateHPUI;
        ItemManager.OnFishCountChanged -= UpdateFishUI;
    }

    private void UpdateHPUI(int playerHP)
    {
        for (int i = 0; i < HPIcons.Length; i++)
        {
            if (i < playerHP)
            {
                HPIcons[i].sprite = HPFull;
            }
            else
            {
                HPIcons[i].sprite = HPEmpty;
            }
        }
    }

    private void UpdateFishUI(int numOfFish)
    {
        fishCollectedText.text = numOfFish.ToString();
    }
}
