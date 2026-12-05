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
    Quaternion baseLocalRot;
    float recoilOffset;
    float recoilPitch;
    LineRenderer tracer;
    float tracerTimer;
    Light muzzleLight;
    GameObject muzzleFlashMesh;
    float muzzleFlashTimer;
    ParticleSystem sparkBurst;

    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;
    public int MagazineSize => magazineSize;
    public bool IsReloading => reloading;
    public float LastHitTime { get; private set; } = -10f;

    void Awake()
    {
        currentAmmo = magazineSize;
        baseLocalPos = transform.localPosition;
        baseLocalRot = transform.localRotation;
        if (fpsCamera == null) Debug.LogError("GunRaycast: asigne FPS Camera.", this);

        SetupShotVFX();
    }

    void SetupShotVFX()
    {
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
        if (unlit == null) unlit = Shader.Find("Sprites/Default");

        // Tracer line
        GameObject tracerObj = new GameObject("ShotTracer");
        tracerObj.transform.SetParent(transform, false);
        tracer = tracerObj.AddComponent<LineRenderer>();
        tracer.startWidth = 0.025f;
        tracer.endWidth = 0.008f;
        tracer.positionCount = 2;
        tracer.enabled = false;
        if (unlit != null)
        {
            Material mat = new Material(unlit);
            mat.color = new Color(3.0f, 2.2f, 0.6f, 1f); // HDR for URP Bloom!
            tracer.material = mat;
        }

        // Muzzle flash light & glow orb
        Transform flashParent = muzzlePoint != null ? muzzlePoint : transform;
        GameObject lightObj = new GameObject("MuzzleLight");
        lightObj.transform.SetParent(flashParent, false);
        muzzleLight = lightObj.AddComponent<Light>();
        muzzleLight.type = LightType.Point;
        muzzleLight.color = new Color(1f, 0.72f, 0.28f);
        muzzleLight.intensity = 6f;
        muzzleLight.range = 7f;
        muzzleLight.enabled = false;

        muzzleFlashMesh = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        muzzleFlashMesh.name = "MuzzleFlashOrb";
        Destroy(muzzleFlashMesh.GetComponent<Collider>());
        muzzleFlashMesh.transform.SetParent(flashParent, false);
        muzzleFlashMesh.transform.localScale = new Vector3(0.10f, 0.10f, 0.22f);
        if (unlit != null)
        {
            Material flashMat = new Material(unlit);
            flashMat.color = new Color(4.0f, 2.6f, 0.8f, 1f);
            muzzleFlashMesh.GetComponent<Renderer>().material = flashMat;
        }
        muzzleFlashMesh.SetActive(false);

        // Reusable impact sparks particle system
        GameObject sparkObj = new GameObject("ImpactSparks");
        sparkBurst = sparkObj.AddComponent<ParticleSystem>();
        var main = sparkBurst.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 0.25f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.12f, 0.28f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3.5f, 8.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.09f);
        main.gravityModifier = 1.2f;
        main.maxParticles = 60;
        var emission = sparkBurst.emission;
        emission.enabled = false;
        var shape = sparkBurst.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 32f;
        shape.radius = 0.03f;
        var psr = sparkBurst.GetComponent<ParticleSystemRenderer>();
        Shader partShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (partShader == null) partShader = unlit;
        if (partShader != null)
        {
            Material pMat = new Material(partShader);
            pMat.color = Color.white;
            psr.material = pMat;
        }
    }

    void Update()
    {
        if (tracer != null && tracer.enabled)
        {
            tracerTimer -= Time.deltaTime;
            if (tracerTimer <= 0f) tracer.enabled = false;
        }

        if (muzzleFlashTimer > 0f)
        {
            muzzleFlashTimer -= Time.deltaTime;
            if (muzzleFlashTimer <= 0f)
            {
                if (muzzleLight != null) muzzleLight.enabled = false;
                if (muzzleFlashMesh != null) muzzleFlashMesh.SetActive(false);
            }
        }

        recoilOffset = Mathf.Lerp(recoilOffset, 0f, Time.deltaTime * 15f);
        recoilPitch = Mathf.Lerp(recoilPitch, 0f, Time.deltaTime * 12f);

        float bobY = Mathf.Sin(Time.time * 2.2f) * 0.004f;
        float reloadDrop = reloading ? -0.10f : 0f;
        transform.localPosition = baseLocalPos + new Vector3(0f, recoilOffset * 0.22f + bobY + reloadDrop, -recoilOffset);
        transform.localRotation = baseLocalRot * Quaternion.Euler(-recoilPitch + (reloading ? 18f : 0f), 0f, 0f);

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
        recoilOffset = 0.075f;
        recoilPitch = 4.5f;
        AudioManager.Instance?.PlayGunshot();

        if (muzzleLight != null) muzzleLight.enabled = true;
        if (muzzleFlashMesh != null)
        {
            muzzleFlashMesh.SetActive(true);
            muzzleFlashMesh.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        }
        muzzleFlashTimer = 0.045f;

        Ray ray = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 startPos = muzzlePoint != null ? muzzlePoint.position : fpsCamera.transform.position + fpsCamera.transform.right * 0.2f - fpsCamera.transform.up * 0.15f + fpsCamera.transform.forward * 0.4f;
        Vector3 endPos = ray.origin + ray.direction * maxDistance;

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitMask, QueryTriggerInteraction.Ignore))
        {
            endPos = hit.point;
            Health target = hit.collider.GetComponentInParent<Health>();
            bool hitEnemy = target != null && !hit.collider.transform.IsChildOf(fpsCamera.transform.root);
            if (hitEnemy)
            {
                target.TakeDamage(damage);
                LastHitTime = Time.time;
                AudioManager.Instance?.PlayHit();
            }
            EmitImpactSparks(hit.point, hit.normal, hitEnemy);
            Debug.DrawLine(ray.origin, hit.point, Color.yellow, 0.4f);
        }

        if (tracer != null)
        {
            tracer.SetPosition(0, startPos);
            tracer.SetPosition(1, endPos);
            tracer.enabled = true;
            tracerTimer = 0.045f;
        }
    }

    void EmitImpactSparks(Vector3 point, Vector3 normal, bool isEnemy)
    {
        if (sparkBurst == null) return;
        sparkBurst.transform.position = point + normal * 0.02f;
        sparkBurst.transform.rotation = Quaternion.LookRotation(normal);
        var main = sparkBurst.main;
        main.startColor = isEnemy
            ? new ParticleSystem.MinMaxGradient(new Color(1f, 0.2f, 0.15f), new Color(0.6f, 0.05f, 0.05f))
            : new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.35f), new Color(1f, 0.45f, 0.1f));
        sparkBurst.Emit(isEnemy ? 14 : 10);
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
