using UnityEngine;

public class SfxManager : MonoBehaviour
{
    public static SfxManager Instance { get; private set; }
    public float GlobalVolume { get { return globalVolume; } set { globalVolume = Mathf.Clamp(value, 0f, 1f);}} 


    [SerializeField] int poolSize = 8;
    [SerializeField] float startingVolume = 0.1f;
    [SerializeField] SoundEffect invalidActionSfx;

    float globalVolume;
    AudioSource[] sources;

    private void Awake()
    {
        globalVolume = startingVolume;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        sources = new AudioSource[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            sources[i] = gameObject.AddComponent<AudioSource>();
            sources[i].playOnAwake = false;
        }
    }

    public void PlayInvalidActionSfx() => Play(invalidActionSfx);

    public void Play(SoundEffect sfx)
    {
        if (sfx == null) return;

        AudioClip clip = sfx.GetClip();
        if (clip == null) return;

        foreach (var source in sources)
        {
            if (source.isPlaying) continue;

            source.clip = clip;
            source.volume = sfx.volume * globalVolume;
            source.pitch = sfx.GetPitch();
            source.Play();
            return;
        }
    }
}