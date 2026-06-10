using System.Collections;
using UnityEngine;

public class HitEffectController : Singleton<HitEffectController>
{
    private const string GhostEventChannelResourcesPath = "So/GhostEventChannel";

    [SerializeField] private GameObject hitEffect;
    [SerializeField] private GhostEventChannel ghostEventChannel;

    protected override void Awake()
    {
        base.Awake();

        if (hitEffect != null)
        {
            hitEffect.SetActive(false);
        }
    }

    private void OnEnable()
    {
        LoadGhostEventChannel();
        if (ghostEventChannel != null)
        {
            ghostEventChannel.GhostWrongHit += HandleGhostWrongHit;
        }
    }

    private void OnDisable()
    {
        if (ghostEventChannel != null)
        {
            ghostEventChannel.GhostWrongHit -= HandleGhostWrongHit;
        }
    }

    public void Play()
    {
        if (hitEffect == null)
        {
            return;
        }

        StopAllCoroutines();
        StartCoroutine(PlayEffect());
    }

    private IEnumerator PlayEffect()
    {
        hitEffect.SetActive(true);
        yield return new WaitForSeconds(0.3f);
        hitEffect.SetActive(false);
    }

    private void HandleGhostWrongHit(GhostBase ghost, GhostData data)
    {
        Play();
    }

    private void LoadGhostEventChannel()
    {
        if (ghostEventChannel == null)
        {
            ghostEventChannel = Resources.Load<GhostEventChannel>(GhostEventChannelResourcesPath);
        }
    }
}
