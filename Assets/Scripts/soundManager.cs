using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class soundManager : MonoBehaviour
{
    //All audio sources that need to be sourced
    [Header("SFX")]
    //Audio Source
    public AudioSource audioSourceSFX;
    //Audio Clips
    public AudioClip walkSFX;
    public AudioClip collectSFX;
    public AudioClip damageSFX;
    public AudioClip cowSFX;
    public AudioClip sheepSFX;
    public AudioClip treeSFX;
    public AudioClip selectSFX;
    public AudioClip errorSFX;
    public AudioClip enemySFX;
    [Header("Walking SFX")]
    public AudioSource audioSourceWalkingSFX;
    public AudioClip walk1SFX;
    public AudioClip walk2SFX;
    [Header("Background Music")]
    public AudioSource audioSourceBGMusic;


    private void Start()
    {
        audioSourceSFX = GetComponent<AudioSource>();
    }

    private static soundManager _instance = null;

    //Makes the singleton
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
        }
        else
        {
            _instance = this;


            DontDestroyOnLoad(_instance);
        }
    }
    public static soundManager Instance
    {
        get
        {
            return _instance;
        }
    }
    public void PlayEnemySFX()
    {
        audioSourceSFX.PlayOneShot(enemySFX, 1.5f);
    }
    public void PlayErrorSFX()
    {
        audioSourceSFX.PlayOneShot(errorSFX, 2f);
    }
    public void PlayWalkSFX()
    {

        audioSourceWalkingSFX.clip = walkSFX;
        audioSourceWalkingSFX.Play();
    }

    public void PlayCollectSFX()
    {
        audioSourceSFX.PlayOneShot(collectSFX, .2f);
    }

    public void PlayDamageSFX()
    {
        audioSourceSFX.PlayOneShot(damageSFX, .1f);
    }
    public void PlayCowSFX()
    {
        audioSourceSFX.PlayOneShot(cowSFX, 2f);
    }
    public void PlaySheepSFX()
    {
        audioSourceSFX.PlayOneShot(sheepSFX, 2f);
    }
    public void PlayTreeSFX()
    {
        audioSourceSFX.PlayOneShot(treeSFX, 2f);
    }
    public void PlaySelectSFX()
    {
        audioSourceSFX.PlayOneShot(selectSFX, 1f);
    }



}

