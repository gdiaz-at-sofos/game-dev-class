using UnityEngine;
using UnityEngine.UI;

public class EnemyUIController : MonoBehaviour
{
    [SerializeField] private Image HPBar;
    [SerializeField] private EnemyHPController enemyHPController;

    private void OnEnable()
    {
        enemyHPController.OnHPChanged += UpdateHPUI;
    }

    private void OnDisable()
    {
        enemyHPController.OnHPChanged -= UpdateHPUI;
    }

    private void UpdateHPUI(int playerHP, int maxHP)
    {
        HPBar.fillAmount = (float)playerHP / maxHP;
    }
}
