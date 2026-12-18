using TMPro;
using UnityEngine;
using UnityEngine.Audio;

public class s_AudioSlider : MonoBehaviour
{

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private AudioMixMode mixMode;



    private void Start()
    {
        mixer.SetFloat("Volume", Mathf.Log10(PlayerPrefs.GetFloat("Volume", 1) * 20));
    }
    public void ChangeValue(float value)
    {
        valueText.SetText($"{value.ToString("")}");

        switch (mixMode)
        {
            case AudioMixMode.LinearAudioSourceVolume:
                audioSource.volume = value; break;

            case AudioMixMode.LinearMixerVolume:
                mixer.SetFloat("Volume",(-80 + value * 80)); break;

            case AudioMixMode.LogrithmicMixerVolume:
                mixer.SetFloat("Volume", Mathf.Log10(value)* 20); break;
        }

        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();
    }

   public enum AudioMixMode
    {
        LinearAudioSourceVolume,
        LinearMixerVolume,
        LogrithmicMixerVolume
    }
}
