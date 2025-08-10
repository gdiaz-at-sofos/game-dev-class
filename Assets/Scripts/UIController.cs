using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private Image[] HPIcons;
    [SerializeField] private Sprite HPFull;
    [SerializeField] private Sprite HPEmpty;
    [SerializeField] private TextMeshProUGUI fishCountText;

    private void OnEnable()
    {
        HealthController.OnHPChanged += UpdateHPUI;
        ItemManager.OnFishCountChanged += UpdateFishUI;
    }

    private void OnDisable()
    {
        HealthController.OnHPChanged -= UpdateHPUI;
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
        fishCountText.text = numOfFish.ToString();
    }
}
