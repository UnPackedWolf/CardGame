using UnityEngine;

[CreateAssetMenu(menuName = "Audio/Sound Effect", fileName = "NewSoundEffect")]
public class SoundEffect : ScriptableObject
{
    public AudioClip[] clips;

    [Range(0f, 1f)] public float volume = 1f;
    [Range(0.5f, 2f)] public float minPitch = 0.95f;
    [Range(0.5f, 2f)] public float maxPitch = 1.05f;

    public AudioClip GetClip() =>
        clips.Length == 0 ? null : clips[Random.Range(0, clips.Length)];

    public float GetPitch() => Random.Range(minPitch, maxPitch);
}