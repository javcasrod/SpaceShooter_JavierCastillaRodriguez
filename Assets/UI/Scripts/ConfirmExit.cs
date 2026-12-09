using UnityEngine;
using UnityEngine.SceneManagement;

public class ConfirmExit : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private Pause pause;

    public void Exit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void CancelExit()
    {
        pause.CancelConfirmation();
    }
}
