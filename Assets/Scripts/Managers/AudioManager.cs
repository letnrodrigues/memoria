using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public class AudioManager : Manager<AudioManager>
{
    [Header("Volume")]
    public float masterVolume = 0.5f;
    public float musicVolume = 0.5f;
    public float sfxVolume = 0.5f;

    [Header("Params")]
    public float crossfadeRate = 1f;

    [SerializeField] GameObject audioSourcePrefab;
    [SerializeField] AudioSourceController musicSource1;
    [SerializeField] AudioSourceController musicSource2;
    [SerializeField] AudioMixer audioMixer;

    public bool isMasterMuted;
    public bool isMusicMuted;
    public bool isSoundMuted;

    private Dictionary<string, AudioClip> _audioClips = new();
    private ObjectPool<GameObject> _pool;
    private bool _isCrossfading;
    private AudioSourceController _currentMusicSource;
    private AudioSourceController _nextMusicSource;

    protected override IEnumerator InitializeSpecifics()
    {
        List<AudioClip> clips = Resources.LoadAll<AudioClip>("Audio").ToList();
        _audioClips = clips.ToDictionary(c => c.name, c => c);

        InitializeFromPlayerPrefs();

        SetMasterVolume(masterVolume);
        SetMusicVolume(musicVolume);
        SetSoundVolume(sfxVolume);

        _currentMusicSource = musicSource1;
        _nextMusicSource = musicSource2;

        _pool = new ObjectPool<GameObject>(
            createFunc: CreatePoolObject,
            actionOnGet: OnPoolGet,
            actionOnRelease: OnPoolRelease,
            actionOnDestroy: OnPoolDestroy,
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50
        );

        SceneManager.activeSceneChanged += OnSceneChange;

        yield return base.InitializeSpecifics();
    }

    private void InitializeFromPlayerPrefs ()
    {
        masterVolume = PlayerPrefs.GetFloat("masterVolume", masterVolume);
        musicVolume = PlayerPrefs.GetFloat("musicVolume", musicVolume);
        sfxVolume = PlayerPrefs.GetFloat("soundVolume", sfxVolume);

        isMasterMuted = Convert.ToBoolean(PlayerPrefs.GetInt("isMasterMuted", 0));
        isMusicMuted = Convert.ToBoolean(PlayerPrefs.GetInt("isMusicMuted", 0));
        isSoundMuted = Convert.ToBoolean(PlayerPrefs.GetInt("isSoundMuted", 0));
    }

    private GameObject CreatePoolObject ()
    {
        GameObject audioSourceObject = Instantiate(audioSourcePrefab, transform);
        return audioSourceObject;
    }

    private void OnPoolGet (GameObject pooledObject) {
        pooledObject.SetActive(true);
    }

    private void OnPoolRelease (GameObject pooledObject)
    {
        pooledObject.SetActive(false);
        pooledObject.transform.SetParent(transform);
    }

    private void OnPoolDestroy (GameObject pooledObject)
    {
        Destroy(pooledObject);
    }

    private void OnSceneChange (Scene current, Scene next)
    {
        _pool.Clear();
    }

    public void MuteMaster()
    {
        audioMixer.SetFloat("Master", -80f);
        isMasterMuted = true;
        PlayerPrefs.SetInt("isMasterMuted", 1);
    }

    public void UnmuteMaster()
    {
        isMasterMuted = false;
        SetMasterVolume(masterVolume);
        PlayerPrefs.SetInt("isMasterMuted", 0);
    }

    public void MuteMusic()
    {
        isMusicMuted = true;
        audioMixer.SetFloat("BGM", -80f);
        PlayerPrefs.SetInt("isMusicMuted", 1);
    }

    public void UnmuteMusic()
    {
        isMusicMuted = false;
        SetMusicVolume(musicVolume);
        PlayerPrefs.SetInt("isMusicMuted", 0);
    }

    public void MuteSound()
    {
        isSoundMuted = true;
        audioMixer.SetFloat("SFX", -80f);
        PlayerPrefs.SetInt("isSoundMuted", 1);
    }

    public void UnmuteSound()
    {
        isSoundMuted = false;
        SetSoundVolume(sfxVolume);
        PlayerPrefs.SetInt("isSoundMuted", 0);
    }

    public void SetMasterVolume(float volume)
    {
        float value = _convertLinearValueToDb(volume);
        if (!isMasterMuted) audioMixer.SetFloat("Master", value);
        masterVolume = volume;
        PlayerPrefs.SetFloat("masterVolume", masterVolume);
    }

    public void SetMusicVolume(float volume)
    {
        float value = _convertLinearValueToDb(volume);
        if (!isMusicMuted) audioMixer.SetFloat("BGM", value);
        musicVolume = volume;
        PlayerPrefs.SetFloat("musicVolume", musicVolume);
    }

    public void SetSoundVolume(float volume)
    {
        float value = _convertLinearValueToDb(volume);
        if (!isSoundMuted) audioMixer.SetFloat("SFX", value);
        sfxVolume = volume;
        PlayerPrefs.SetFloat("soundVolume", sfxVolume);
    }

    public void PlayMusic(string musicName)
    {
        if (_audioClips.TryGetValue(musicName, out AudioClip clip))
        {
            // Only crossfade if there is something already playing
            if (!_currentMusicSource.isPlaying) _currentMusicSource.PlaySound(clip);
            else StartCoroutine(QueueCrossfadeMusic(clip));
        }
        else
        {
            Debug.Log("Audioclip with name " + musicName + " not found");
            return;
        }
    }

    public void StopMusic()
    {
        _currentMusicSource.Stop();
        _nextMusicSource.Stop();
    }

    public void PlaySound(string audioClipName)
    {
        if (_audioClips.TryGetValue(audioClipName, out AudioClip clip))
        {
            GameObject AudioSourceObject = _pool.Get();
            AudioSourceController sourceController = AudioSourceObject.GetComponent<AudioSourceController>();
            sourceController.PlaySound(clip);

            StartCoroutine(ReturnToPoolAfter(AudioSourceObject, clip.length));
        }
        else
        {
            Debug.Log("Audioclip with name " + audioClipName + " not found");
            return;
        }
    }

    private IEnumerator ReturnToPoolAfter(GameObject sourceController, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        _pool.Release(sourceController);
    }

    private IEnumerator QueueCrossfadeMusic(AudioClip newMusic)
    {
        while (_isCrossfading)
        {
            yield return null;
        }

        yield return StartCoroutine(CrossfadeMusic(newMusic));
    }

    private IEnumerator CrossfadeMusic (AudioClip newMusic)
    {
        _isCrossfading = true;

        _nextMusicSource.volume = 0;
        _nextMusicSource.PlaySound(newMusic);

        // Default volume of the Audio Sources; do not mistake it for the Audio Mixer volumes
        float defaultVolume = 1f;

        float scaledRate = crossfadeRate * defaultVolume;
        while (_currentMusicSource.volume > 0)
        {
            _currentMusicSource.volume -= scaledRate * Time.deltaTime;
            _nextMusicSource.volume += scaledRate * Time.deltaTime;

            yield return null;
        }

        AudioSourceController temp = _currentMusicSource;

        _currentMusicSource = _nextMusicSource;
        _currentMusicSource.volume = defaultVolume;

        _nextMusicSource = temp;
        _nextMusicSource.Stop();

        _isCrossfading = false;
    }

    private float _convertLinearValueToDb(float value)
    {
        value = Math.Max(value, 0.00001f);
        return Mathf.Log10(value) * 20f;
    }
}
