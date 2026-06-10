using UnityEngine;

public enum BgmType
{
    Main
}

public enum SfxType
{
    UseItem,
    BuyItem,
    SellItem,
    Click,
    Cat,
    Attack,
    Hit,
    NextPage
}

[CreateAssetMenu(fileName = "SoundLibrary", menuName = "Sound/Sound Library")]
public class SoundLibrary : ScriptableObject
{
    [SerializeField] private BgmEntry[] bgmClips;
    [SerializeField] private SfxEntry[] sfxClips;

    public AudioClip GetBgm(BgmType type)
    {
        if (bgmClips == null)
        {
            return null;
        }

        for (int i = 0; i < bgmClips.Length; i++)
        {
            if (bgmClips[i].Type == type)
            {
                return bgmClips[i].Clip;
            }
        }

        return null;
    }

    public bool TryGetSfx(SfxType type, out SfxEntry entry)
    {
        if (sfxClips == null)
        {
            entry = null;
            return false;
        }

        for (int i = 0; i < sfxClips.Length; i++)
        {
            if (sfxClips[i].Type == type)
            {
                entry = sfxClips[i];
                return true;
            }
        }

        entry = null;
        return false;
    }
}
