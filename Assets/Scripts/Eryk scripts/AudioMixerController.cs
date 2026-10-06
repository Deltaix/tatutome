using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioMixerController : MonoBehaviour
{
    private static AudioMixerController _instance;

    public static AudioMixerController Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<AudioMixerController>();
                if (_instance == null)
                {
                    GameObject singleton = new GameObject("AudioMixerController");
                    _instance = singleton.AddComponent<AudioMixerController>();
                }
            }
            return _instance;
        }
    }

    [Header("Audio Mixer")]
    [SerializeField]
    private AudioMixer mixer;

    [Header("Sliders")]
    [SerializeField]
    private Slider musicSlider;

    [SerializeField]
    private Slider sfxSlider;

    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip minigameMusic;

    [SerializeField]
    private AudioClip defaultMusic;

    [SerializeField]
    private AudioClip concertMusic;

    [SerializeField]
    private AudioClip conversationMusic;

    [SerializeField]
    private AudioClip lastDayMusic;

    [SerializeField]
    private AudioClip finalMusic;

    private void Awake()
    {
        PlayerPrefs.DeleteAll();
        DontDestroyOnLoad(this);
    }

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

    public void ChangeClip(string newClipName)
    {
        FadeTrackTransitionAsync(GetAudioClip(newClipName));
    }

    private async Task FadeTrackTransitionAsync(AudioClip newClip)
    {
        float targetSliderValue = musicSlider.value;
        float targetDecibels = Mathf.Log10(Mathf.Clamp(targetSliderValue, 0.0001f, 1f)) * 20f;
        float fadeDuration = 2;

        mixer.GetFloat("MusicVolume", out float startPower);
        float currentTime = 0f;

        while (currentTime < fadeDuration)
        {
            currentTime += Time.deltaTime;
            float newVol = Mathf.Lerp(startPower, -80f, currentTime / fadeDuration);
            mixer.SetFloat("MusicVolume", newVol);

            await Task.Yield();
        }
        mixer.SetFloat("MusicVolume", -80f);

        audioSource.Stop();
        audioSource.clip = newClip;
        if (newClip == lastDayMusic)
        {
            mixer.SetFloat("MusicVolume", targetDecibels * 0.8f);
        }
        else
        {
            mixer.SetFloat("MusicVolume", targetDecibels);
        }
        audioSource.Play();
    }

    // TODO: clip names should be consts
    public void StartClip(string clipName)
    {
        if (!audioSource.isPlaying)
        {
            audioSource.clip = GetAudioClip(clipName);
            audioSource.Play();
        }
    }

    private AudioClip GetAudioClip(string clipName)
    {
        return clipName switch
        {
            Utils.Songs.CONCERT => concertMusic,
            Utils.Songs.CONVERSATION => conversationMusic,
            Utils.Songs.FINAL => finalMusic,
            Utils.Songs.LAST_DAY => lastDayMusic,
            Utils.Songs.MINIGAME => minigameMusic,
            _ => defaultMusic,
        };
    }
}
