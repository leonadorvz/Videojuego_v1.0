using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunRaycast : MonoBehaviour
{
    [SerializeField] Camera fpsCamera;
    [SerializeField] int damage = 25;
    [SerializeField] float maxDistance = 100f;
    [SerializeField] float shotsPerSecond = 5f;
    [SerializeField] int magazineSize = 12;
    [SerializeField] int reserveAmmo = 48;
    [SerializeField] float reloadSeconds = 1.8f;
    [SerializeField] LayerMask hitMask = ~0;
    [SerializeField] Transform muzzlePoint;

    float nextShot;
    bool reloading;
    int currentAmmo;
    Vector3 baseLocalPos;
    float recoilOffset;
    LineRenderer tracer;
    float tracerTimer;

    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;
    public int MagazineSize => magazineSize;
    public bool IsReloading => reloading;
    public float LastHitTime { get; private set; } = -10f;

    void Awake()
    {
        currentAmmo = magazineSize;
        baseLocalPos = transform.localPosition;
        if (fpsCamera == null) Debug.LogError("GunRaycast: asigne FPS Camera.", this);

        GameObject tracerObj = new GameObject("ShotTracer");
        tracerObj.transform.SetParent(transform, false);
        tracer = tracerObj.AddComponent<LineRenderer>();
        tracer.startWidth = 0.03f;
        tracer.endWidth = 0.01f;
        tracer.positionCount = 2;
        tracer.enabled = false;
        Shader s = Shader.Find("Universal Render Pipeline/Unlit");
        if (s == null) s = Shader.Find("Sprites/Default");
        if (s != null)
        {
            Material mat = new Material(s);
            mat.color = new Color(1f, 0.85f, 0.25f, 1f);
            tracer.material = mat;
        }
    }

    void Update()
    {
        if (tracer != null && tracer.enabled)
        {
            tracerTimer -= Time.deltaTime;
            if (tracerTimer <= 0f) tracer.enabled = false;
        }

        recoilOffset = Mathf.Lerp(recoilOffset, 0f, Time.deltaTime * 14f);
        transform.localPosition = baseLocalPos + new Vector3(0f, recoilOffset * 0.25f, -recoilOffset);

        if (GameManager.Instance != null && (GameManager.Instance.Finished || GameManager.Instance.IsPaused)) return;
        if (Mouse.current == null || Keyboard.current == null || fpsCamera == null) return;

        if (Keyboard.current.rKey.wasPressedThisFrame && !reloading) StartCoroutine(Reload());
        if (Mouse.current.leftButton.isPressed && !reloading && Time.time >= nextShot) Shoot();
    }

    void Shoot()
    {
        if (currentAmmo <= 0)
        {
            nextShot = Time.time + 0.35f;
            AudioManager.Instance?.PlayEmpty();
            if (reserveAmmo > 0 && !reloading) StartCoroutine(Reload());
            return;
        }

        currentAmmo--;
        nextShot = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
        recoilOffset = 0.08f;
        AudioManager.Instance?.PlayGunshot();

        Ray ray = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 startPos = muzzlePoint != null ? muzzlePoint.position : fpsCamera.transform.position + fpsCamera.transform.right * 0.2f - fpsCamera.transform.up * 0.15f + fpsCamera.transform.forward * 0.4f;
        Vector3 endPos = ray.origin + ray.direction * maxDistance;

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitMask, QueryTriggerInteraction.Ignore))
        {
            endPos = hit.point;
            Health target = hit.collider.GetComponentInParent<Health>();
            if (target != null && !hit.collider.transform.IsChildOf(fpsCamera.transform.root))
            {
                target.TakeDamage(damage);
                LastHitTime = Time.time;
                AudioManager.Instance?.PlayHit();
            }
            Debug.DrawLine(ray.origin, hit.point, Color.yellow, 0.4f);
        }

        if (tracer != null)
        {
            tracer.SetPosition(0, startPos);
            tracer.SetPosition(1, endPos);
            tracer.enabled = true;
            tracerTimer = 0.05f;
        }
    }

    public void AddAmmo(int amount)
    {
        if (amount > 0) reserveAmmo += amount;
    }

    IEnumerator Reload()
    {
        if (currentAmmo >= magazineSize || reserveAmmo <= 0) yield break;
        reloading = true;
        AudioManager.Instance?.PlayReload();
        yield return new WaitForSeconds(reloadSeconds);
        int count = Mathf.Min(magazineSize - currentAmmo, reserveAmmo);
        currentAmmo += count;
        reserveAmmo -= count;
        reloading = false;
    }
}
