using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] string levelSceneName = "Level01";
    [SerializeField] GameObject levelSelectPanel;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
        AudioManager.EnsureInstance();
    }

    public void Play()
    {
        SceneManager.LoadScene(levelSceneName);
    }

    public void PlayLevel(int levelNumber)
    {
        int clamped = Mathf.Clamp(levelNumber, 1, 12);
        SceneManager.LoadScene($"Level{clamped:00}");
    }

    public void ToggleLevelSelect()
    {
        if (levelSelectPanel != null)
            levelSelectPanel.SetActive(!levelSelectPanel.activeSelf);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
