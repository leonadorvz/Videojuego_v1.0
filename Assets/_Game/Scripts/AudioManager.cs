using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    AudioSource sfxSource;
    AudioSource ambientSource;

    AudioClip gunshotClip;
    AudioClip enemyShotClip;
    AudioClip reloadClip;
    AudioClip emptyClip;
    AudioClip hitClip;
    AudioClip playerHurtClip;
    AudioClip pickupClip;
    AudioClip stepClip;
    AudioClip victoryClip;
    AudioClip defeatClip;
    AudioClip ambientClip;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.volume = 0.65f;

        ambientSource = gameObject.AddComponent<AudioSource>();
        ambientSource.playOnAwake = false;
        ambientSource.loop = true;
        ambientSource.spatialBlend = 0f;
        ambientSource.volume = 0.14f;

        GenerateClips();
        ambientSource.clip = ambientClip;
        ambientSource.Play();
    }

    public static AudioManager EnsureInstance()
    {
        if (Instance != null) return Instance;
        GameObject go = new GameObject("AudioManager");
        return go.AddComponent<AudioManager>();
    }

    public void PlayGunshot() => PlayOneShot(gunshotClip, 0.7f);
    public void PlayEnemyShot() => PlayOneShot(enemyShotClip, 0.45f);
    public void PlayReload() => PlayOneShot(reloadClip, 0.55f);
    public void PlayEmpty() => PlayOneShot(emptyClip, 0.45f);
    public void PlayHit() => PlayOneShot(hitClip, 0.6f);
    public void PlayPlayerHurt() => PlayOneShot(playerHurtClip, 0.65f);
    public void PlayPickup() => PlayOneShot(pickupClip, 0.6f);
    public void PlayStep() => PlayOneShot(stepClip, 0.22f);
    public void PlayVictory() => PlayOneShot(victoryClip, 0.75f);
    public void PlayDefeat() => PlayOneShot(defeatClip, 0.75f);

    void PlayOneShot(AudioClip clip, float volume)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip, volume);
    }

    void GenerateClips()
    {
        gunshotClip = CreateNoiseBurst("Gunshot", 0.14f, 180f, 50f, 12f);
        enemyShotClip = CreateNoiseBurst("EnemyShot", 0.11f, 260f, 80f, 15f);
        reloadClip = CreateToneSequence("Reload", new[] { 420f, 0f, 640f }, 0.08f);
        emptyClip = CreateTone("Empty", 0.05f, 950f, 22f);
        hitClip = CreateTone("Hit", 0.06f, 1300f, 25f);
        playerHurtClip = CreateNoiseBurst("Hurt", 0.16f, 120f, 45f, 10f);
        pickupClip = CreateToneSequence("Pickup", new[] { 523.25f, 659.25f, 783.99f }, 0.07f);
        stepClip = CreateNoiseBurst("Step", 0.05f, 90f, 40f, 28f);
        victoryClip = CreateToneSequence("Victory", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.14f);
        defeatClip = CreateToneSequence("Defeat", new[] { 349.23f, 311.13f, 261.63f }, 0.18f);
        ambientClip = CreateAmbientHum("Ambient", 3.0f);
    }

    AudioClip CreateNoiseBurst(string clipName, float duration, float startFreq, float endFreq, float decay)
    {
        int sr = 22050;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sr * duration));
        float[] data = new float[samples];
        System.Random rng = new System.Random(clipName.GetHashCode());
        float phase = 0f;
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sr;
            float p = (float)i / samples;
            float env = Mathf.Exp(-decay * t);
            float freq = Mathf.Lerp(startFreq, endFreq, p);
            phase += 2f * Mathf.PI * freq / sr;
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            data[i] = Mathf.Clamp((noise * 0.65f + Mathf.Sin(phase) * 0.35f) * env, -1f, 1f);
        }
        AudioClip clip = AudioClip.Create(clipName, samples, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateTone(string clipName, float duration, float freq, float decay)
    {
        int sr = 22050;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sr * duration));
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sr;
            float env = Mathf.Exp(-decay * t);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.7f;
        }
        AudioClip clip = AudioClip.Create(clipName, samples, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateToneSequence(string clipName, float[] freqs, float noteDuration)
    {
        int sr = 22050;
        int noteSamples = Mathf.Max(1, Mathf.RoundToInt(sr * noteDuration));
        int total = noteSamples * freqs.Length;
        float[] data = new float[total];
        for (int n = 0; n < freqs.Length; n++)
        {
            float freq = freqs[n];
            for (int i = 0; i < noteSamples; i++)
            {
                float t = (float)i / sr;
                float p = (float)i / noteSamples;
                float env = Mathf.Sin(Mathf.PI * p);
                data[n * noteSamples + i] = freq > 0f ? Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.55f : 0f;
            }
        }
        AudioClip clip = AudioClip.Create(clipName, total, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateAmbientHum(string clipName, float duration)
    {
        int sr = 22050;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sr * duration));
        float[] data = new float[samples];
        System.Random rng = new System.Random(1337);
        float lp = 0f;
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sr;
            float n = (float)(rng.NextDouble() * 2.0 - 1.0);
            lp = lp * 0.96f + n * 0.04f;
            float hum = Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.15f + Mathf.Sin(2f * Mathf.PI * 82.4f * t) * 0.08f;
            data[i] = Mathf.Clamp(lp * 0.8f + hum, -1f, 1f);
        }
        AudioClip clip = AudioClip.Create(clipName, samples, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }
}
