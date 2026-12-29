using UnityEngine;

public class AudioSourceController : MonoBehaviour
{
    private AudioSource _audioSource;

    public float volume { get => _audioSource.volume; set => _audioSource.volume = value; }
    public bool isPlaying => _audioSource.isPlaying;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(AudioClip clip)
    {
        _audioSource.clip = clip;
        _audioSource.pitch = 1f;
        _audioSource.Play();
    }

    public void Stop()
    {
        _audioSource.Stop();
    }
}
