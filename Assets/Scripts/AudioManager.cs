using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public Sound[] MusicSound, SfxSound;
    public AudioSource MusicSource, SfxSource;



    private void Awake()
    {

        if (Instance== null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }
    void Update()
    {

    }
    private void Start()
    {
        PlayMusic("Theme");

    }

    public void PlayMusic(string name)
    {
        Sound s = Array.Find(MusicSound, x => x.name == name);

        if (s == null)
        {
            Debug.Log("Sound NotFound");
        }
        else
        {
            MusicSource.clip = s.clip;
            MusicSource.Play();
        }
    }

    public void PlaySFX(string name)
    {
        Sound s = Array.Find(SfxSound, x => x.name == name);

        if (s == null)
        {
            Debug.Log("Sound NotFound");
        }
        else
        {
            SfxSource.PlayOneShot(s.clip);
        }
    }

    public void MusicVolume(float volume)
    {
        MusicSource.volume = volume;
    }

    public void SFXVolume(float volume)
    {
        SfxSource.volume = volume;

    }

}
