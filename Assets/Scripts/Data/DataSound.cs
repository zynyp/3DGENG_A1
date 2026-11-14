using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "DataSound", menuName = "Data/Sound")]
public class DataSound : ScriptableObject
{
    [SerializeField] private AudioSource origin;
    [SerializeField] private AudioClip[] sounds;

    [SerializeField] private float volumeMin;
    [SerializeField] private float volumeMax;

    [SerializeField] private float pitchMin;
    [SerializeField] private float pitchMax;

    public void Play(Vector3 pos, Transform parent = null)
    {
        AudioSource source = Instantiate(origin, pos, Quaternion.identity);
        
        if (parent != null) source.transform.SetParent(parent);

        AudioClip clip = sounds[Random.Range(0, sounds.Length)];

        source.clip = clip;

        float volume = Random.Range(volumeMin, volumeMax);
        float pitch  = Random.Range( pitchMin,  pitchMax);

        AudioVolumeModifier modifier = source.gameObject.AddComponent<AudioVolumeModifier>();
        modifier.volume = volume;

        source.pitch = pitch;

        Destroy(source.gameObject, clip.length / pitch);
        source.Play();

        source.gameObject.SetActive(true);
    }
}
