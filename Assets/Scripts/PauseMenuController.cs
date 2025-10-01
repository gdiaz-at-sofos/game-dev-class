using UnityEngine;

public class PauseMenuController : MonoBehaviour
{
  [SerializeField] private GameObject pauseMenuUI;

  void Start()
  {
    pauseMenuUI.SetActive(false);
  }

  public void OpenPauseMenu()
  {
    pauseMenuUI.SetActive(true);
    GameManager.Instance.PauseGame();
  }

  public void ClosePauseMenu()
  {
    pauseMenuUI.SetActive(false);
    GameManager.Instance.ResumeGame();
  }

  public void OnResumeButton()
  {
    GameManager.Instance.ResumeGame();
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