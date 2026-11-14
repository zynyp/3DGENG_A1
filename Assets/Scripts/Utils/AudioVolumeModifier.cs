using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioVolumeModifier : MonoBehaviour
{
    [NonSerialized] public float volume;
    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    private void Start()
    {
        source.volume = Mathf.Min(volume, 1.0f);
    }

    private void OnAudioFilterRead(float[] data, int channels)
    {
        if (volume > 1.0f)
            for (int i = 0; i < data.Length; i++) data[i] *= volume;
    }
}
