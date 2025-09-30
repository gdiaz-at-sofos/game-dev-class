using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private Image HPBar;
    [SerializeField] private TextMeshProUGUI fishCollectedText;
    [SerializeField] private TextMeshProUGUI fishGoalText;

    private void Start()
    {
        fishGoalText.text = LevelManager.Instance.GetFishGoal().ToString();
    }

    private void OnEnable()
    {
        // TODO: Change to PlayerManager
        PlayerHPController.OnHPChanged += UpdateHPUI;
        ItemManager.OnFishCountChanged += UpdateFishUI;
    }

    private void OnDisable()
    {
        PlayerHPController.OnHPChanged -= UpdateHPUI;
        ItemManager.OnFishCountChanged -= UpdateFishUI;
    }

    private void UpdateHPUI(int playerHP, int maxHP)
    {
        HPBar.fillAmount = (float)playerHP / maxHP;
    }

    private void UpdateFishUI(int numOfFish)
    {
        fishCollectedText.text = numOfFish.ToString();
    }
}
