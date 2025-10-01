using UnityEngine;

public class VictoryMenuController : MonoBehaviour
{
  [SerializeField] private GameObject victoryMenuUI;

  void Start()
  {
    victoryMenuUI.SetActive(false);
  }

  public void OpenVictoryMenu()
  {
    victoryMenuUI.SetActive(true);
    GameManager.Instance.PauseGame();
  }

  public void OnRestartButton()
  {
    GameManager.Instance.RestartGame();
  }

  public void OnExitButton()
  {
    GameManager.Instance.ExitGame();
  }
}