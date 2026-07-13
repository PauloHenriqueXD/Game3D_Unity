using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
    public AudioSource bgmSource;

    [Header("SFX Pool")]
    public AudioSource sfxSourcePrefab; // prefab com AudioSource configurado como 3D (spatialBlend = 1)
    public int poolSize = 16;
    private Queue<AudioSource> sfxPool;

    [Header("Volumes")]
    [Range(0f, 1f)] public float musicVolume = 1f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    protected override void Awake()
    {
        base.Awake();
        LoadVolumes();
        InitPool();
    }

    private void InitPool()
    {
        sfxPool = new Queue<AudioSource>();
        for (int i = 0; i < poolSize; i++)
        {
            var src = Instantiate(sfxSourcePrefab, transform);
            src.gameObject.SetActive(false);
            sfxPool.Enqueue(src);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (Camera.main == null) return;
        PlaySFXAtPosition(clip, Camera.main.transform.position);
    }

    public void PlaySFXAtPosition(AudioClip clip, Vector3 position)
    {
        if (sfxPool.Count == 0) return; // pool esgotado, ignora (evita erro em combates grandes)

        var src = sfxPool.Dequeue();
        src.transform.position = position;
        src.clip = clip;
        src.volume = sfxVolume;
        src.gameObject.SetActive(true);
        src.Play();

        StartCoroutine(ReturnToPool(src, clip.length));
    }

    private IEnumerator ReturnToPool(AudioSource src, float delay)
    {
        yield return new WaitForSeconds(delay);
        src.gameObject.SetActive(false);
        sfxPool.Enqueue(src);
    }
    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource.clip == clip) return;
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = volume;
        bgmSource.volume = volume;
        PlayerPrefs.SetFloat("musicVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;
        PlayerPrefs.SetFloat("sfxVolume", volume);
        PlayerPrefs.Save();
    }

    public void LoadVolumes()
    {
        musicVolume = PlayerPrefs.GetFloat("musicVolume", musicVolume);
        sfxVolume = PlayerPrefs.GetFloat("sfxVolume", sfxVolume);
        bgmSource.volume = musicVolume;
    }
}