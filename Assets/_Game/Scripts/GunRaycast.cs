using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunRaycast : MonoBehaviour
{
    [SerializeField] Camera fpsCamera;
    [SerializeField] int damage = 25;
    [SerializeField] float maxDistance = 140f;
    [SerializeField] float shotsPerSecond = 5f;
    [SerializeField] int magazineSize = 15;
    [SerializeField] int reserveAmmo = 60;
    [SerializeField] float reloadSeconds = 1.6f;
    [SerializeField] LayerMask hitMask = ~0;
    [SerializeField] Transform muzzlePoint;

    [Header("Armas y Miras (ADS Clic Derecho)")]
    [SerializeField] GameObject[] weaponModels;
    [SerializeField] float defaultFOV = 68f;
    [SerializeField] float adsSpeed = 12f;

    struct WeaponSpec
    {
        public string Name;
        public int Damage;
        public float ShotsPerSec;
        public int MagSize;
        public float AdsFOV;
        public bool SniperScope;
        public Vector3 AdsLocalPos;
    }

    static readonly WeaponSpec[] Specs = new WeaponSpec[]
    {
        new WeaponSpec { Name="AR-A1 (Mira Holográfica 1.6x)",   Damage=25, ShotsPerSec=5.5f, MagSize=15, AdsFOV=42f, SniperScope=false, AdsLocalPos=new Vector3(0.09f, -0.29f, 0.44f) },
        new WeaponSpec { Name="AR-B Táctico (Punto Rojo 1.5x)",  Damage=20, ShotsPerSec=7.5f, MagSize=24, AdsFOV=45f, SniperScope=false, AdsLocalPos=new Vector3(0.09f, -0.29f, 0.44f) },
        new WeaponSpec { Name="AK-47 (Mira ACOG 2.0x)",          Damage=35, ShotsPerSec=4.2f, MagSize=18, AdsFOV=34f, SniperScope=false, AdsLocalPos=new Vector3(0.09f, -0.29f, 0.42f) },
        new WeaponSpec { Name="DMR Francotirador (Mira 3.2x)",   Damage=55, ShotsPerSec=2.2f, MagSize=8,  AdsFOV=21f, SniperScope=true,  AdsLocalPos=new Vector3(0.00f, -0.24f, 0.36f) },
    };

    float nextShot;
    bool reloading;
    int currentAmmo;
    int activeWeaponIndex;
    Vector3 hipLocalPos;
    Quaternion baseLocalRot;
    float recoilOffset;
    float recoilPitch;
    LineRenderer tracer;
    float tracerTimer;
    Light muzzleLight;
    GameObject muzzleFlashMesh;
    float muzzleFlashTimer;
    ParticleSystem sparkBurst;
    FPSPlayer fpsPlayer;
    float adsBlend;

    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;
    public int MagazineSize => magazineSize;
    public bool IsReloading => reloading;
    public bool IsAiming { get; private set; }
    public bool IsSniperScope => Specs[activeWeaponIndex].SniperScope && adsBlend > 0.65f;
    public string CurrentWeaponName => Specs[activeWeaponIndex].Name;
    public int ActiveWeaponIndex => activeWeaponIndex;
    public float LastHitTime { get; private set; } = -10f;
    public float LastHeadshotTime { get; private set; } = -10f;

    void Awake()
    {
        hipLocalPos = transform.localPosition;
        baseLocalRot = transform.localRotation;
        fpsPlayer = GetComponentInParent<FPSPlayer>();
        if (fpsCamera == null) Debug.LogError("GunRaycast: asigne FPS Camera.", this);
        SetupShotVFX();
    }

    void Start()
    {
        int saved = Mathf.Clamp(PlayerPrefs.GetInt("SelectedWeapon", 0), 0, Specs.Length - 1);
        SelectWeapon(saved, true);
    }

    public void SelectWeapon(int index, bool refillMag = false)
    {
        int clamped = Mathf.Clamp(index, 0, Specs.Length - 1);
        if (reloading)
        {
            StopAllCoroutines();
            reloading = false;
        }

        activeWeaponIndex = clamped;
        PlayerPrefs.SetInt("SelectedWeapon", activeWeaponIndex);

        WeaponSpec s = Specs[activeWeaponIndex];
        damage = s.Damage;
        shotsPerSecond = s.ShotsPerSec;
        magazineSize = s.MagSize;
        if (refillMag || currentAmmo > magazineSize)
            currentAmmo = magazineSize;

        if (weaponModels != null && weaponModels.Length > 0)
        {
            for (int i = 0; i < weaponModels.Length; i++)
            {
                if (weaponModels[i] != null)
                    weaponModels[i].SetActive(i == activeWeaponIndex);
            }
        }
    }

    void SetupShotVFX()
    {
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
        if (unlit == null) unlit = Shader.Find("Sprites/Default");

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
            mat.color = new Color(3.0f, 2.2f, 0.6f, 1f);
            tracer.material = mat;
        }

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
        muzzleFlashMesh.transform.localScale = new Vector3(0.09f, 0.09f, 0.20f);
        if (unlit != null)
        {
            Material flashMat = new Material(unlit);
            flashMat.color = new Color(4.0f, 2.6f, 0.8f, 1f);
            muzzleFlashMesh.GetComponent<Renderer>().material = flashMat;
        }
        muzzleFlashMesh.SetActive(false);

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

        bool canControl = (GameManager.Instance == null || (!GameManager.Instance.Finished && !GameManager.Instance.IsPaused))
                          && Mouse.current != null && Keyboard.current != null && fpsCamera != null;

        // Weapon hotkeys 1, 2, 3, 4
        if (canControl)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) SelectWeapon(0, true);
            else if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectWeapon(1, true);
            else if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectWeapon(2, true);
            else if (Keyboard.current.digit4Key.wasPressedThisFrame) SelectWeapon(3, true);
        }

        // Right-Click ADS (Aim Down Sights)
        IsAiming = canControl && !reloading && Mouse.current.rightButton.isPressed;
        adsBlend = Mathf.MoveTowards(adsBlend, IsAiming ? 1f : 0f, Time.deltaTime * adsSpeed);

        WeaponSpec spec = Specs[activeWeaponIndex];
        if (fpsCamera != null)
        {
            fpsCamera.fieldOfView = Mathf.Lerp(defaultFOV, spec.AdsFOV, adsBlend);
        }
        if (fpsPlayer != null)
        {
            fpsPlayer.SensitivityMultiplier = Mathf.Lerp(1f, spec.AdsFOV / defaultFOV, adsBlend);
        }

        // Hide 3D gun mesh when fully zoomed into Sniper Scope overlay so view is crystal clear
        if (weaponModels != null && activeWeaponIndex < weaponModels.Length && weaponModels[activeWeaponIndex] != null)
        {
            weaponModels[activeWeaponIndex].SetActive(!IsSniperScope);
        }

        recoilOffset = Mathf.Lerp(recoilOffset, 0f, Time.deltaTime * 15f);
        recoilPitch = Mathf.Lerp(recoilPitch, 0f, Time.deltaTime * 12f);

        float bobY = IsAiming ? 0f : Mathf.Sin(Time.time * 2.2f) * 0.004f;
        float reloadDrop = reloading ? -0.10f : 0f;
        Vector3 targetPos = Vector3.Lerp(hipLocalPos, spec.AdsLocalPos, adsBlend);
        transform.localPosition = targetPos + new Vector3(0f, recoilOffset * 0.20f + bobY + reloadDrop, -recoilOffset);
        transform.localRotation = baseLocalRot * Quaternion.Euler(-recoilPitch + (reloading ? 18f : 0f), 0f, 0f);

        if (!canControl) return;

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
        recoilOffset = IsAiming ? 0.035f : 0.075f;
        recoilPitch = IsAiming ? 2.0f : 4.5f;
        AudioManager.Instance?.PlayGunshot();

        if (muzzleLight != null) muzzleLight.enabled = true;
        if (muzzleFlashMesh != null && !IsSniperScope)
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

            // Check Headshot FIRST (1-shot kill!)
            HitboxHead head = hit.collider.GetComponent<HitboxHead>();
            Health target = head != null ? head.OwnerHealth : hit.collider.GetComponentInParent<Health>();
            bool hitEnemy = target != null && !hit.collider.transform.IsChildOf(fpsCamera.transform.root);

            if (hitEnemy)
            {
                if (head != null)
                {
                    target.TakeDamage(target.Maximum); // Instant 1-shot Headshot!
                    LastHeadshotTime = Time.time;
                    LastHitTime = Time.time;
                    AudioManager.Instance?.PlayPickup(); // Crisp headshot chime!
                }
                else
                {
                    target.TakeDamage(damage);
                    LastHitTime = Time.time;
                    AudioManager.Instance?.PlayHit();
                }
            }
            EmitImpactSparks(hit.point, hit.normal, hitEnemy);
            Debug.DrawLine(ray.origin, hit.point, head != null ? Color.red : Color.yellow, 0.4f);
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
