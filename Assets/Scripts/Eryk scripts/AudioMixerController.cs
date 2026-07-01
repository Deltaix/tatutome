using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioMixerController : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer mixer;

    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;


    private void Start()
    {
        float music = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 1f);

        musicSlider.value = music;
        sfxSlider.value = sfx;


        SetMusicVolume(music);
        SetSFXVolume(sfx);


        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }


    public void SetMusicVolume(float value)
    {
        // Convertimos 0-1 a decibelios
        float volume = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;

        mixer.SetFloat("MusicVolume", volume);

        PlayerPrefs.SetFloat("MusicVolume", value);
    }


    public void SetSFXVolume(float value)
    {
        float volume = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;

        mixer.SetFloat("SFXVolume", volume);

        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}