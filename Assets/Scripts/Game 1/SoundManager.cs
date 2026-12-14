using System.Collections;
using UnityEngine;
using System;
using UnityEngine.Rendering;

public class SoundManager : MonoBehaviour
{
    public Sound[] sounds;
    public string menuMusic;
    private string currMusic;
    public float transitionTime = 1f;
    public static SoundManager instance;
    [HideInInspector]
    public float musicVol = 1;
    [HideInInspector]
    public float soundVol = 1;
    public int musicNum = 2;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            musicVol = 1;
            soundVol = 1;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        foreach (Sound s in sounds)
        {
            s.audioSource = gameObject.AddComponent<AudioSource>();
            s.audioSource.clip = s.clip;
            s.audioSource.volume = s.volume;
            s.audioSource.pitch = s.pitch;
            s.audioSource.loop = s.Loop;
        }

        Play(menuMusic, 0);
        currMusic = menuMusic;
    }

    private void Update()
    {
        for (int i = 0; i < sounds.Length; i++)
        {
            if (i < musicNum)
            {
                sounds[i].audioSource.volume = sounds[i].volume * musicVol;
            }
            else
            {
                sounds[i].audioSource.volume = sounds[i].volume * soundVol;
            }
        }
    }

    public void SwitchMusic(string music)
    {
        if (currMusic == music)
        {
            return;
        }

        if (currMusic != "null")
        {
            Sound C = Array.Find(sounds, sound => sound.Name == currMusic);
            StartCoroutine(FadeOut(C));
        }

        if (music != "null")
        {
            Sound M = Array.Find(sounds, sound => sound.Name == music);
            StartCoroutine(FadeIn(M));
        }

        currMusic = music;
    }

    public void Play(string AudioName, float delay)
    {
        StartCoroutine(Playing(AudioName, delay));
    }

    IEnumerator Playing(string name, float delay)
    {
        yield return new WaitForSeconds(delay);
        Sound s = Array.Find(sounds, sound => sound.Name == name);

        if (s != null)
        {
            float p = s.pitch + UnityEngine.Random.Range(-s.pitchBend, s.pitchBend);
            AudioSource a = s?.audioSource;
            a.pitch = p;
            a.Play();
        }
    }

    private IEnumerator FadeOut(Sound s)
    {
        float t = 0;

        while (t < transitionTime)
        {
            t += Time.deltaTime;
            s.audioSource.volume = Mathf.Lerp(s.volume * musicVol, 0, t / transitionTime);
            yield return null;
        }

        s.audioSource.Stop();
    }

    private IEnumerator FadeIn(Sound s)
    {
        yield return new WaitForSeconds(transitionTime);
        s.audioSource.Play();
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime;
            s.audioSource.volume = Mathf.Lerp(0, s.volume * musicVol, t / transitionTime);
            yield return null;
        }
    }

    public Sound GetAudioSource(string soundName)
    {
        Sound s = Array.Find(sounds, sound => sound.Name == soundName);
        return s;
    }

    public void SetMusicVolume(int musicNum, float volume)
    {
        for (int i = 0; i < musicNum; i++)
        {
            musicVol = volume;
            sounds[i].audioSource.volume = sounds[i].volume * musicVol;
        }
    }

    public void SetSoundVolume(int musicNum, float volume)
    {
        for (int i = musicNum; i < sounds.Length; i++)
        {
            soundVol = volume;
            sounds[i].audioSource.volume = sounds[i].volume * soundVol;
        }
    }
}
