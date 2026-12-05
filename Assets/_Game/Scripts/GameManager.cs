using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] Health playerHealth;
    [SerializeField] int requiredEnemies = 3;
    [SerializeField] int levelNumber = 1;
    [SerializeField] string levelTitle = "Nivel 1 - Puesto de Avanzada";
    [SerializeField] string nextLevelSceneName = "Level02";

    public int Defeated { get; private set; }
    public int RequiredEnemies => requiredEnemies;
    public int LevelNumber => levelNumber;
    public string LevelTitle => levelTitle;
    public string NextLevelSceneName => nextLevelSceneName;
    public bool Finished { get; private set; }
    public bool Victory { get; private set; }
    public bool IsPaused { get; private set; }
    public string EndMessage { get; private set; } = "";

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Time.timeScale = 1f;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (!Finished && playerHealth != null)
        {
            if (playerHealth.IsDead)
            {
                End("MISIÓN FALLIDA", false);
                return;
            }
            if (playerHealth.transform.position.y < -15f)
            {
                playerHealth.TakeDamage(playerHealth.Maximum);
                End("MISIÓN FALLIDA", false);
                return;
            }
        }

        if (!Finished && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (Finished) return;
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;
        FPSPlayer fps = FindFirstObjectByType<FPSPlayer>();
        if (fps != null)
        {
            fps.InputEnabled = !IsPaused;
            if (IsPaused) fps.ReleaseCursor();
            else fps.LockCursor();
        }
    }

    public void EnemyDefeated()
    {
        if (Finished) return;
        Defeated++;
        if (Defeated >= requiredEnemies)
        {
            int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);
            if (levelNumber + 1 > unlocked)
            {
                PlayerPrefs.SetInt("UnlockedLevel", Mathf.Min(12, levelNumber + 1));
                PlayerPrefs.Save();
            }
            PlayerPrefs.SetInt($"LevelCompleted_{levelNumber}", 1);
            PlayerPrefs.Save();

            string msg = levelNumber >= 12 ? "¡CAMPAÑA COMPLETADA! (12/12)" : "MISIÓN COMPLETADA";
            End(msg, true);
        }
    }

    void End(string message, bool isVictory)
    {
        Finished = true;
        Victory = isVictory;
        IsPaused = false;
        Time.timeScale = 1f;
        EndMessage = message;

        if (isVictory) AudioManager.Instance?.PlayVictory();
        else AudioManager.Instance?.PlayDefeat();

        FPSPlayer fps = FindFirstObjectByType<FPSPlayer>();
        if (fps != null) { fps.InputEnabled = false; fps.ReleaseCursor(); }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(nextLevelSceneName))
            SceneManager.LoadScene(nextLevelSceneName);
        else
            SceneManager.LoadScene("MainMenu");
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
