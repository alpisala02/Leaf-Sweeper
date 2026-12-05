using UnityEngine;

public class GameManager : MonoBehaviour
{
    private const float DefaultMusicVolume = 0.1f;
    private const float DefaultSfxVolume = 0.2f;
    private const float LeafSfxMinInterval = 0.05f;

    public static GameManager Instance { get; private set; }

    public float Sensitivity = 15f;
    public float SensMultiplier = 2f;

    // Sounds
    public AudioClip[] leaves;
    public AudioClip[] steps;
    public AudioClip music;
    public AudioClip pickUpSound;
    public AudioClip swipeSound;
    public AudioClip trashSound;
    public AudioClip bagSound;
    public AudioSource musicSource, SfxSource, AmbientSource;

    private float lastLeafSfxTime = float.NegativeInfinity;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Initialize default volumes in Awake so UI scripts reading them in Start see valid values.
        if (musicSource != null)
        {
            musicSource.volume = DefaultMusicVolume;
            musicSource.loop = true;
        }

        if (SfxSource != null)
        {
            SfxSource.volume = DefaultSfxVolume;
        }

        if (AmbientSource != null)
        {
            AmbientSource.loop = true;
        }
    }

    private void Start()
    {
        PlaySong();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void PlaySong()
    {
        if (musicSource == null || music == null)
        {
            return;
        }

        if (musicSource.clip == music && musicSource.isPlaying)
        {
            return;
        }

        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StartAmbient()
    {
        if (AmbientSource == null || AmbientSource.isPlaying)
        {
            return;
        }

        AmbientSource.loop = true;
        AmbientSource.Play();
    }

    public void StopAmbient()
    {
        if (AmbientSource == null || !AmbientSource.isPlaying)
        {
            return;
        }

        AmbientSource.Stop();
    }

    public void PlayLeafSfx()
    {
        if (Time.unscaledTime - lastLeafSfxTime < LeafSfxMinInterval)
        {
            return;
        }

        lastLeafSfxTime = Time.unscaledTime;
        PlayRandomSfx(leaves);
    }

    public void PlayStepSfx()
    {
        PlayRandomSfx(steps);
    }

    public void PlayPickupSfx() => PlaySfx(pickUpSound);

    public void PlaySwipeSfx() => PlaySfx(swipeSound);

    public void PlayTrashSfx() => PlaySfx(trashSound);

    public void PlayBagSfx() => PlaySfx(bagSound);

    private void PlaySfx(AudioClip clip)
    {
        if (SfxSource == null || clip == null)
        {
            return;
        }

        SfxSource.PlayOneShot(clip);
    }

    private void PlayRandomSfx(AudioClip[] clips)
    {
        if (SfxSource == null || clips == null || clips.Length == 0)
        {
            return;
        }

        int rand = Random.Range(0, clips.Length);
        AudioClip clip = clips[rand];
        if (clip != null)
        {
            SfxSource.PlayOneShot(clip);
        }
    }
}
