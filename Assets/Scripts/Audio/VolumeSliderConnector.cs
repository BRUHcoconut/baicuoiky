using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSliderConnector : MonoBehaviour
{
    public enum Channel { BGM, SFX }
    public Channel channel = Channel.BGM;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
    }

    private void OnEnable()
    {
        if (AudioManager.Instance == null) return;

        slider.SetValueWithoutNotify(
            channel == Channel.BGM ? AudioManager.Instance.BGMVolume : AudioManager.Instance.SFXVolume
        );

        slider.onValueChanged.RemoveListener(OnSliderChanged);
        slider.onValueChanged.AddListener(OnSliderChanged);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    private void OnSliderChanged(float value)
    {
        if (AudioManager.Instance == null) return;

        if (channel == Channel.BGM)
            AudioManager.Instance.SetBGMVolume(value);
        else
            AudioManager.Instance.SetSFXVolume(value);
    }
}