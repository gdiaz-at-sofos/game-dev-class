using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private Image HPBar;
    [SerializeField] private TextMeshProUGUI timerNumberText;

    private void Start()
    {
        timerNumberText.text = LevelManager.Instance.GetTimeLimit().ToString();
    }

    private void OnEnable()
    {
        // TODO: Change to PlayerManager
        PlayerHPController.OnHPChanged += UpdateHPUI;
        LevelManager.OnTimeChanged += UpdateTimerUI;
    }

    private void OnDisable()
    {
        PlayerHPController.OnHPChanged -= UpdateHPUI;
        LevelManager.OnTimeChanged -= UpdateTimerUI;
    }

    private void UpdateHPUI(int playerHP, int maxHP)
    {
        HPBar.fillAmount = (float)playerHP / maxHP;
    }

    private void UpdateTimerUI(float remainingTime)
    {
        timerNumberText.text = Mathf.FloorToInt(remainingTime).ToString();
    }
}
