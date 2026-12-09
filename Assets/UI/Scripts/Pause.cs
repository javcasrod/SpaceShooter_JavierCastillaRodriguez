using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject confirmPanel;
    private bool isPaused;
    private bool isConfirm;

    public void TogglePause()
    {
        if (isConfirm) return;
 
        if (isPaused) ResumeGame();
        else PauseGame();
    }
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void ReturnToMenu()
    {
        isConfirm = true;
        pausePanel.SetActive(false);
        confirmPanel.SetActive(true);
    }

    public void CancelConfirmation()
    {
        isConfirm = false;
        confirmPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void SetConfirm(bool value)
    {
        isConfirm = value;
    }
}
