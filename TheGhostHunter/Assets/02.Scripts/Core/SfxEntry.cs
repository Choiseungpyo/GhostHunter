using System;
using UnityEngine;

[Serializable]
public class SfxEntry
{
    [SerializeField] private SfxType type;
    [SerializeField] private AudioClip clip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField, Min(0f)] private float startTime;

    public SfxType Type => type;
    public AudioClip Clip => clip;
    public float Volume => volume;
    public float StartTime => startTime;
}
