using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShooterHUD : MonoBehaviour
{
    [SerializeField] Health playerHealth;
    [SerializeField] GunRaycast gun;
    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text ammoText;
    [SerializeField] TMP_Text objectiveText;
    [SerializeField] TMP_Text levelInfoText;
    [SerializeField] TMP_Text endText;
    [SerializeField] TMP_Text endHintText;
    [SerializeField] GameObject endPanel;
    [SerializeField] GameObject nextLevelButton;
    [SerializeField] GameObject pausePanel;
    [SerializeField] Image damageOverlay;
    [SerializeField] TMP_Text crosshairText;

    [Header("Miras ADS, Arma y Headshot")]
    [SerializeField] TMP_Text weaponText;
    [SerializeField] TMP_Text headshotText;
    [SerializeField] GameObject adsDotOverlay;
    [SerializeField] GameObject sniperScopeOverlay;

    float damageAlpha;

    void Start()
    {
        if (playerHealth != null)
            playerHealth.OnDamaged += HandlePlayerDamaged;
    }

    void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnDamaged -= HandlePlayerDamaged;
    }

    void HandlePlayerDamaged(int amount)
    {
        damageAlpha = 0.42f;
    }

    void Update()
    {
        if (playerHealth != null && healthText != null)
            healthText.text = $"VIDA: {playerHealth.Current}/{playerHealth.Maximum}";

        if (gun != null)
        {
            if (ammoText != null)
                ammoText.text = gun.IsReloading ? "RECARGANDO..." : $"MUNICIÓN: {gun.CurrentAmmo}/{gun.ReserveAmmo}";

            if (weaponText != null)
                weaponText.text = $"{gun.CurrentWeaponName}  [1-4: Cambiar | Clic Der.: Mira]";

            bool isHeadshot = (Time.time - gun.LastHeadshotTime) < 1.1f;
            if (headshotText != null)
                headshotText.gameObject.SetActive(isHeadshot);

            bool sniperScope = gun.IsSniperScope;
            bool adsDot = gun.IsAiming && !sniperScope;

            if (sniperScopeOverlay != null) sniperScopeOverlay.SetActive(sniperScope);
            if (adsDotOverlay != null) adsDotOverlay.SetActive(adsDot);

            if (crosshairText != null)
            {
                bool recentHit = (Time.time - gun.LastHitTime) < 0.14f;
                crosshairText.gameObject.SetActive(!sniperScope && !adsDot);
                crosshairText.text = recentHit ? "×" : "+";
                crosshairText.color = isHeadshot ? new Color(1f, 0.85f, 0.15f, 1f) : (recentHit ? new Color(1f, 0.25f, 0.25f, 1f) : Color.white);
            }
        }

        if (damageOverlay != null)
        {
            damageAlpha = Mathf.MoveTowards(damageAlpha, 0f, Time.deltaTime * 1.4f);
            damageOverlay.color = new Color(0.85f, 0.05f, 0.05f, damageAlpha);
        }

        if (GameManager.Instance == null) return;

        if (levelInfoText != null)
            levelInfoText.text = GameManager.Instance.LevelTitle;

        if (objectiveText != null)
            objectiveText.text = $"OBJETIVO: {GameManager.Instance.Defeated}/{GameManager.Instance.RequiredEnemies}";

        if (pausePanel != null)
            pausePanel.SetActive(GameManager.Instance.IsPaused && !GameManager.Instance.Finished);

        if (endPanel != null)
            endPanel.SetActive(GameManager.Instance.Finished);

        if (nextLevelButton != null)
            nextLevelButton.SetActive(GameManager.Instance.Finished && GameManager.Instance.Victory && GameManager.Instance.LevelNumber < 12);

        if (endText != null)
            endText.text = GameManager.Instance.EndMessage;

        if (endHintText != null && GameManager.Instance.Finished)
        {
            if (GameManager.Instance.Victory && GameManager.Instance.LevelNumber < 12)
                endHintText.text = "ENTER: REINICIAR  |  N: SIGUIENTE NIVEL  |  M: MENÚ";
            else
                endHintText.text = "ENTER PARA REINICIAR  |  M: MENÚ PRINCIPAL";
        }

        if (GameManager.Instance.Finished && Keyboard.current != null)
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
                GameManager.Instance.Restart();
            else if (GameManager.Instance.Victory && GameManager.Instance.LevelNumber < 12 && Keyboard.current.nKey.wasPressedThisFrame)
                GameManager.Instance.NextLevel();
            else if (Keyboard.current.mKey.wasPressedThisFrame)
                GameManager.Instance.ReturnToMenu();
        }
    }
}
