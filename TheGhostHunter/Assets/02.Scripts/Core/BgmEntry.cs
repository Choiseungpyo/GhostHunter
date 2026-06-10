using System;
using UnityEngine;

[Serializable]
public class BgmEntry
{
    [SerializeField] private BgmType type;
    [SerializeField] private AudioClip clip;

    public BgmType Type => type;
    public AudioClip Clip => clip;
}
