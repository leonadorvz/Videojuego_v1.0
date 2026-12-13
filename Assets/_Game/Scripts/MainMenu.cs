using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] string levelSceneName = "Level01";
    [SerializeField] GameObject levelSelectPanel;
    [SerializeField] GameObject weaponSelectPanel;
    [SerializeField] TMP_Text selectedWeaponLabel;

    static readonly string[] WeaponNames = {
        "AR-A1 (Mira Holográfica 1.6x · Equilibrado)",
        "AR-B Táctico (Punto Rojo 1.5x · Alta Cadencia)",
        "AK-47 (Mira ACOG 2.0x · Alto Daño)",
        "DMR Francotirador Silenciado (Mira Telescópica 3.2x · Precisión)"
    };

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
        AudioManager.EnsureInstance();
        RefreshWeaponLabel();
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
        if (weaponSelectPanel != null) weaponSelectPanel.SetActive(false);
        if (levelSelectPanel != null)
            levelSelectPanel.SetActive(!levelSelectPanel.activeSelf);
    }

    public void ToggleWeaponSelect()
    {
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        if (weaponSelectPanel != null)
            weaponSelectPanel.SetActive(!weaponSelectPanel.activeSelf);
        RefreshWeaponLabel();
    }

    public void SelectWeapon(int index)
    {
        int clamped = Mathf.Clamp(index, 0, WeaponNames.Length - 1);
        PlayerPrefs.SetInt("SelectedWeapon", clamped);
        PlayerPrefs.Save();
        AudioManager.Instance?.PlayPickup();
        RefreshWeaponLabel();
    }

    void RefreshWeaponLabel()
    {
        if (selectedWeaponLabel == null) return;
        int idx = Mathf.Clamp(PlayerPrefs.GetInt("SelectedWeapon", 0), 0, WeaponNames.Length - 1);
        selectedWeaponLabel.text = $"ARMA EQUIPADA: {WeaponNames[idx]}";
    }

    public void Exit()
    {
        Application.Quit();
    }
}
