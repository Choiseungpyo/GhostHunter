using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    private const string GhostEventChannelResourcesPath = "So/GhostEventChannel";
    private const string SoundLibraryResourcesPath = "So/SoundLibrary";

    [SerializeField] private SoundLibrary soundLibrary;
    [SerializeField] private AudioSource bgmPlayer;
    [SerializeField] private AudioSource sfxPlayer;
    [SerializeField] private GhostEventChannel ghostEventChannel;

    protected override void Awake()
    {
        base.Awake();
        CacheAudioSources();
        LoadSoundLibrary();
    }

    private void OnEnable()
    {
        LoadGhostEventChannel();
        if (ghostEventChannel != null)
        {
            ghostEventChannel.GhostKilled += PlayGhostKilledSound;
            ghostEventChannel.GhostWrongHit += PlayGhostWrongHitSound;
        }
    }

    private void OnDisable()
    {
        if (ghostEventChannel != null)
        {
            ghostEventChannel.GhostKilled -= PlayGhostKilledSound;
            ghostEventChannel.GhostWrongHit -= PlayGhostWrongHitSound;
        }
    }

    public void PlayBgm(BgmType type)
    {
        AudioClip clip = soundLibrary != null ? soundLibrary.GetBgm(type) : null;
        if (bgmPlayer == null || clip == null)
        {
            return;
        }

        bgmPlayer.clip = clip;
        bgmPlayer.loop = true;
        bgmPlayer.Play();
    }

    public void PlaySfx(SfxType type)
    {
        if (sfxPlayer == null || soundLibrary == null || !soundLibrary.TryGetSfx(type, out SfxEntry entry) || entry.Clip == null)
        {
            return;
        }

        sfxPlayer.Stop();
        sfxPlayer.clip = entry.Clip;
        sfxPlayer.volume = entry.Volume;
        sfxPlayer.loop = false;
        sfxPlayer.time = GetPlayableStartTime(entry);
        sfxPlayer.Play();
    }

    private void PlayGhostKilledSound(GhostBase ghost, GhostData data)
    {
        if (data == null)
        {
            return;
        }

        PlaySfx(data.GhostType == GhostType.Yellow ? SfxType.Cat : SfxType.Attack);
    }

    private void PlayGhostWrongHitSound(GhostBase ghost, GhostData data)
    {
        PlaySfx(SfxType.Hit);
    }

    private void CacheAudioSources()
    {
        if (sfxPlayer == null)
        {
            sfxPlayer = GetComponent<AudioSource>();
        }

        if (bgmPlayer == null)
        {
            Transform bgmTransform = transform.Find("BGM");
            bgmPlayer = bgmTransform != null ? bgmTransform.GetComponent<AudioSource>() : null;
        }
    }

    private float GetPlayableStartTime(SfxEntry entry)
    {
        if (entry.Clip.length <= 0f)
        {
            return 0f;
        }

        return Mathf.Clamp(entry.StartTime, 0f, entry.Clip.length - 0.01f);
    }

    private void LoadGhostEventChannel()
    {
        if (ghostEventChannel == null)
        {
            ghostEventChannel = Resources.Load<GhostEventChannel>(GhostEventChannelResourcesPath);
        }
    }

    private void LoadSoundLibrary()
    {
        if (soundLibrary == null)
        {
            soundLibrary = Resources.Load<SoundLibrary>(SoundLibraryResourcesPath);
        }
    }
}
