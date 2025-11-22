using System;
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
   public static AudioManager instance;

    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSourser;


    [SerializeField] AudioClip[] sfxClips;

    bool isMute;
    private void Awake()
    {
        if(instance == null) 
            instance = this;
        else
            Destroy(gameObject);

        GameEvents.OnMuteClick += OnMuteClik;
        GameEvents.OnGameStart += OnGameStart;


        GameEvents.OnDestroyPairs += OnDestroyPairs;
    }


    

    private void OnDisable()
    {
        GameEvents.OnMuteClick -= OnMuteClik;
        GameEvents.OnGameStart -= OnGameStart;
        GameEvents.OnDestroyPairs -= OnDestroyPairs;
    }

    private void OnDestroyPairs(Vector2 vector)
    {
        PlaySfx(1);
    }

    private void OnGameStart()
    {   
        if(!musicSource.isPlaying)
            PlayMusic();
    }

    private void OnMuteClik()
    {
        isMute = !isMute;
        musicSource.mute = isMute;

    }

    private void Start()
    {
        PlaySfx(0);

        if (GameSettings.Instance.isSoiundEffectMutedPermanetly())
        {
            musicSource.mute = true;
            isMute = true;
        }
        else
        {
            musicSource.mute = false;
            isMute = false;
        }
    }

    public void PlayMusic()
    {
        musicSource.Play();
    }


    public void PlaySfx(int index)
    {
        sfxSourser.PlayOneShot(sfxClips[index]);
    }
}
