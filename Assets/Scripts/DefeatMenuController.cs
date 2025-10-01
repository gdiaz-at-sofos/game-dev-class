using UnityEngine;

public class DefeatMenuController : MonoBehaviour
{
  [SerializeField] private GameObject defeatMenuUI;

  void Start()
  {
    defeatMenuUI.SetActive(false);
  }

  public void OpenDefeatMenu()
  {
    defeatMenuUI.SetActive(true);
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