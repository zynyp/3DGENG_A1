using UnityEngine;

[CreateAssetMenu(fileName = "DataSound", menuName = "Data/Sound")]
public class DataSound : ScriptableObject
{
    [SerializeField] private AudioSource origin;
    [SerializeField] private AudioClip[] sounds;

    [SerializeField] private float volumeMin;
    [SerializeField] private float volumeMax;

    [SerializeField] private float pitchMin;
    [SerializeField] private float pitchMax;

    public void Play(Vector3 pos, Transform parent = null, float volumeMul = 1.0f, float pitchMul = 1.0f, int nLoops = 1)
    {
        AudioSource source = Instantiate(origin, pos, Quaternion.identity);
        
        if (parent != null) source.transform.SetParent(parent);

        AudioClip clip = sounds[Random.Range(0, sounds.Length)];

        source.clip = clip;

        float volume = Random.Range(volumeMin, volumeMax) * volumeMul;
        float pitch  = Random.Range( pitchMin,  pitchMax) * pitchMul;

        AudioVolumeModifier modifier = source.gameObject.AddComponent<AudioVolumeModifier>();
        modifier.volume = volume;

        source.pitch = pitch;

        source.loop = true;
        source.Play();

        if (nLoops > 0) Destroy(source.gameObject, nLoops * clip.length / pitch);

        source.gameObject.SetActive(true);
    }
}
