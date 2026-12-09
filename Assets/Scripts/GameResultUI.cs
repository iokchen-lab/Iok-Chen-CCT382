using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameResultUI : MonoBehaviour
{
    public GameEventSO winEvent;
    public GameEventSO loseEvent;

    [Header("Health Reset")]
    public GameEventSO healthData;
    public float startingHealth = 100f;

    [Header("UI")]
    public GameObject resultPanel;
    public TMP_Text resultText;

    private bool ended;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (healthData != null)
            healthData.currentHealth = startingHealth;

        resultPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (winEvent != null)
            winEvent.RegisterListener(ShowWin);

        if (loseEvent != null)
            loseEvent.RegisterListener(ShowLose);
    }

    private void OnDisable()
    {
        if (winEvent != null)
            winEvent.UnregisterListener(ShowWin);

        if (loseEvent != null)
            loseEvent.UnregisterListener(ShowLose);
    }

    private void ShowWin()
    {
        ShowResult("YOU WIN");
    }

    private void ShowLose()
    {
        ShowResult("GAME OVER");
    }

    private void ShowResult(string message)
    {
        if (ended) return;
        ended = true;

        resultText.text = message;
        resultPanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }
}