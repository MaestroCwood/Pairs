using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsSounds : MonoBehaviour
{
    [SerializeField] AudioMixer musicSource;

    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    private void Start()
    {
        float dB;
        if (musicSource.GetFloat("Music", out dB))
        {
            // Переводим dB обратно в 0–1
            musicSlider.value = Mathf.Pow(10f, dB / 20f);
        }

        if (musicSource.GetFloat("Sfx", out dB))
        {
            sfxSlider.value = Mathf.Pow(10f, dB / 20f);
        }
    }
    public void SetVolumeMusic(float volume)
    {
        if (volume <= 0.0001f)
            volume = 0.0001f; 

        float dB = Mathf.Log10(volume) * 20f;
        musicSource.SetFloat("Music", dB);
    }

    public void SetVolumeSfx(float volume)
    {
    
        float dB = Mathf.Log10(volume) * 20f;
        musicSource.SetFloat("Sfx", dB);
    }

}
